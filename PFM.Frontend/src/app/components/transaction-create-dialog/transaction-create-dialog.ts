import { Component, computed, DestroyRef, inject, signal } from '@angular/core';
import { takeUntilDestroyed, toSignal } from '@angular/core/rxjs-interop';
import {
  AbstractControl,
  FormBuilder,
  ReactiveFormsModule,
  ValidationErrors,
  Validators,
} from '@angular/forms';
import {
  MAT_DIALOG_DATA,
  MatDialog,
  MatDialogModule,
  MatDialogRef,
} from '@angular/material/dialog';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatIconModule } from '@angular/material/icon';
import { HttpErrorResponse } from '@angular/common/http';
import {
  catchError,
  combineLatest,
  debounceTime,
  distinctUntilChanged,
  of,
  startWith,
  switchMap,
  tap,
} from 'rxjs';
import { CategoryApiService } from '@core/api/category-api.service';
import { CurrencyOption, ExchangeRateApiService } from '@core/api/exchange-rate-api.service';
import { CategoryHttpResource } from '@core/http-resources/category.http-resource';
import { CategoryData, CategoryDialog } from '../category-dialog/category-dialog';
import { CategoryType } from '@core/models/category.model';
import { TransactionDto, TransactionRequest } from '@core/models/transaction.model';
import { MonthService } from '@core/state/month.service';
import { FormatCurrencyPipe } from '@shared/pipes/format-currency.pipe';
import { toLocalIsoDate, todayLocalIsoDate } from '@shared/utils/local-date';

interface CategoryOption {
  id: string;
  name: string;
  type: CategoryType;
}

export interface TransactionCreateDialogData {
  categories: CategoryOption[];
  /** The transaction to edit; omitted or null to create a new one. */
  transaction?: TransactionDto | null;
}

const BASE_CURRENCY = 'EUR';

/** Same limit as `TransactionModel.NameMaxLength` in the backend. */
export const TRANSACTION_NAME_MAX_LENGTH = 200;

/** Rejects values consisting only of whitespace (`Validators.required` accepts them). */
function notBlankValidator(control: AbstractControl<string>): ValidationErrors | null {
  const value = control.value ?? '';
  return value.length > 0 && value.trim().length === 0 ? { blank: true } : null;
}

/** Used when the currency list cannot be loaded. */
const FALLBACK_CURRENCIES: CurrencyOption[] = [
  { code: 'CHF', name: 'Swiss Franc' },
  { code: 'EUR', name: 'Euro' },
  { code: 'GBP', name: 'British Pound' },
  { code: 'USD', name: 'US Dollar' },
];

type RateState =
  | { status: 'idle' }
  | { status: 'loading' }
  | { status: 'loaded'; rate: number; date: string }
  | { status: 'error' };

@Component({
  selector: 'app-transaction-create-dialog',
  standalone: true,
  imports: [
    FormatCurrencyPipe,
    ReactiveFormsModule,
    MatDialogModule,
    MatButtonModule,
    MatFormFieldModule,
    MatInputModule,
    MatSelectModule,
    MatIconModule,
  ],
  templateUrl: './transaction-create-dialog.html',
  styleUrl: './transaction-create-dialog.scss',
})
export class TransactionCreateDialog {
  private readonly fb = inject(FormBuilder);
  private readonly exchangeRates = inject(ExchangeRateApiService);
  private readonly dialog = inject(MatDialog);
  private readonly categoryApi = inject(CategoryApiService);
  private readonly categoryResource = inject(CategoryHttpResource);
  private readonly monthService = inject(MonthService);

  private readonly dialogRef = inject(
    MatDialogRef<TransactionCreateDialog, TransactionRequest>
  );

  protected readonly data =
    inject<TransactionCreateDialogData>(MAT_DIALOG_DATA);

  /** The transaction being edited, or null when a new one is created. */
  private readonly transaction = this.data.transaction ?? null;

  protected readonly isEdit = this.transaction !== null;

  protected readonly nameMaxLength = TRANSACTION_NAME_MAX_LENGTH;

  /** Starts with the passed categories; categories created in this dialog are added. */
  private readonly categories = signal<CategoryOption[]>(this.data.categories);

  protected readonly categoryError = signal<string | null>(null);

  protected readonly form = this.fb.nonNullable.group({
    name: [
      this.transaction?.name ?? '',
      [Validators.required, notBlankValidator, Validators.maxLength(TRANSACTION_NAME_MAX_LENGTH)],
    ],
    date: [this.transaction?.date ?? this.defaultDate(), Validators.required],
    /** Amount in the selected currency; stored amounts are always in EUR. */
    amount: [this.transaction?.amount ?? 0, [Validators.required, Validators.min(0.01)]],
    currency: [BASE_CURRENCY, Validators.required],
    /** 1 unit of `currency` = `rate` EUR. Prefilled from the API, editable by the user. */
    rate: [1, [Validators.required, Validators.min(0.000001)]],
    type: [this.transaction?.type ?? ('' as CategoryType | ''), Validators.required],
    /** Disabled until a type is chosen; only categories of that type are offered. */
    categoryId: [
      { value: this.transaction?.categoryId ?? '', disabled: !this.transaction },
      Validators.required,
    ],
  });

  protected readonly currencies = toSignal(
    this.exchangeRates
      .getCurrencies()
      .pipe(catchError(() => of(FALLBACK_CURRENCIES))),
    { initialValue: FALLBACK_CURRENCIES }
  );

  protected readonly rateState = signal<RateState>({ status: 'idle' });

  protected readonly formValue = toSignal(this.form.valueChanges, {
    initialValue: this.form.getRawValue(),
  });

  /** Income or expense as chosen in the first dropdown; null until one is chosen. */
  protected readonly selectedType = computed<CategoryType | null>(
    () => this.formValue().type || null
  );

  protected readonly filteredCategories = computed(() => {
    const type = this.selectedType();
    return type ? this.categories().filter((c) => c.type === type) : [];
  });

  protected readonly isForeignCurrency = computed(
    () => this.formValue().currency !== BASE_CURRENCY
  );

  /** True when the user changed the rate away from the fetched one. */
  protected readonly isRateManual = computed(() => {
    const state = this.rateState();
    return (
      this.isForeignCurrency() &&
      state.status === 'loaded' &&
      this.formValue().rate !== state.rate
    );
  });

  /** Amount converted to EUR, rounded to cents. This is what gets saved. */
  protected readonly amountInEur = computed(() => {
    const { amount, rate, currency } = this.formValue();
    const factor = currency === BASE_CURRENCY ? 1 : (rate ?? 0);
    return Math.round((amount ?? 0) * factor * 100) / 100;
  });

  constructor() {
    const { currency, date, type, categoryId } = this.form.controls;
    const destroyRef = inject(DestroyRef);

    // A new type invalidates the chosen category, which must be of that type.
    type.valueChanges.pipe(takeUntilDestroyed(destroyRef)).subscribe((value) => {
      categoryId.reset('');
      this.categoryError.set(null);
      if (value) categoryId.enable();
      else categoryId.disable();
    });

    combineLatest([
      currency.valueChanges.pipe(startWith(currency.value)),
      date.valueChanges.pipe(startWith(date.value)),
    ])
      .pipe(
        debounceTime(250),
        distinctUntilChanged(([c1, d1], [c2, d2]) => c1 === c2 && d1 === d2),
        tap(([code]) => {
          if (code === BASE_CURRENCY) {
            this.rateState.set({ status: 'idle' });
            this.form.controls.rate.setValue(1);
          }
        }),
        switchMap(([code, isoDate]) => {
          if (code === BASE_CURRENCY || !isoDate) return of(null);
          this.rateState.set({ status: 'loading' });
          return this.exchangeRates.getRateToEur(code, isoDate).pipe(
            tap((r) => {
              this.rateState.set({ status: 'loaded', rate: r.rate, date: r.date });
              this.form.controls.rate.setValue(r.rate);
            }),
            catchError(() => {
              this.rateState.set({ status: 'error' });
              return of(null);
            })
          );
        }),
        takeUntilDestroyed(destroyRef)
      )
      .subscribe();
  }

  /** Creates a category of the selected type via the category dialog and selects it. */
  protected openCreateCategoryDialog(): void {
    const type = this.selectedType();
    if (!type) return;

    this.dialog
      .open<CategoryDialog, CategoryData>(CategoryDialog, {
        width: '400px',
        maxWidth: '95vw',
        data: {
          title: type === 'Income' ? 'New income category' : 'New expense category',
          saveButton: 'Create',
          category: null,
          fixedType: type,
        },
      })
      .afterClosed()
      .subscribe((request) => {
        if (!request) return;

        this.categoryError.set(null);
        this.categoryApi.create(request).subscribe({
          next: (created) => {
            this.categories.update((list) => [...list, created]);
            // The type may have been changed while the request was running.
            if (this.form.controls.type.value === created.type) {
              this.form.controls.categoryId.setValue(created.id);
            }
            this.categoryResource.categories.reload();
          },
          error: (error: HttpErrorResponse) => {
            this.categoryError.set(
              error.status === 409
                ? `Category "${request.name}" already exists`
                : 'The category could not be created'
            );
          },
        });
      });
  }

  /** Restores the rate fetched from the API after a manual change. */
  protected resetRate(): void {
    const state = this.rateState();
    if (state.status === 'loaded') {
      this.form.controls.rate.setValue(state.rate);
    }
  }

  /** Today if it lies in the selected month, else the 1st of the selected month. */
  private defaultDate(): string {
    const today = todayLocalIsoDate();
    const { year, month } = this.monthService.selected();
    const firstOfMonth = toLocalIsoDate(new Date(year, month - 1, 1));
    return today.slice(0, 7) === firstOfMonth.slice(0, 7) ? today : firstOfMonth;
  }

  protected formatDate(isoDate: string): string {
    const [year, month, day] = isoDate.split('-');
    return `${month}/${day}/${year}`;
  }

  protected save(): void {
    if (this.form.invalid || this.rateState().status === 'loading') {
      this.form.markAllAsTouched();
      return;
    }

    const amount = this.amountInEur();
    if (amount < 0.01) {
      this.form.controls.amount.setErrors({ min: true });
      this.form.markAllAsTouched();
      return;
    }

    const { name, date, categoryId } = this.form.getRawValue();
    this.dialogRef.close({ name: name.trim(), date, amount, categoryId });
  }

  protected cancel(): void {
    this.dialogRef.close();
  }
}
