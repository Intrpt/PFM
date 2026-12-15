import { HttpErrorResponse } from '@angular/common/http';
import { Component, computed, inject } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import {
  MAT_DIALOG_DATA,
  MatDialogActions,
  MatDialogClose,
  MatDialogContent,
  MatDialogTitle,
} from '@angular/material/dialog';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressBarModule } from '@angular/material/progress-bar';
import { SummaryHttpResource } from '@core/http-resources/summary.http-resource';
import { CategoryTotalDto } from '@core/models/summary.model';
import { YearMonth } from '@core/state/month.service';
import { FormatCurrencyPipe } from '@shared/pipes/format-currency.pipe';
import { APP_LOCALE } from '@shared/utils/browser-locale';

export type MonthlySummaryData = YearMonth;

/** Panel class of the dialog; the global print styles (styles.scss) print only this panel. */
export const MONTHLY_SUMMARY_PANEL_CLASS = 'monthly-summary-panel';

const monthFormat = new Intl.DateTimeFormat(APP_LOCALE, { month: 'long', year: 'numeric' });
const percentFormat = new Intl.NumberFormat(APP_LOCALE, { style: 'percent', maximumFractionDigits: 1 });

/** Read-only, printable overview of one month: totals, categories and budget vs. actual. */
@Component({
  selector: 'app-monthly-summary-dialog',
  imports: [
    FormatCurrencyPipe,
    MatButtonModule,
    MatDialogActions,
    MatDialogClose,
    MatDialogContent,
    MatDialogTitle,
    MatIconModule,
    MatProgressBarModule,
  ],
  providers: [SummaryHttpResource],
  templateUrl: './monthly-summary-dialog.html',
  styleUrl: './monthly-summary-dialog.scss',
})
export class MonthlySummaryDialog {
  private readonly resource = inject(SummaryHttpResource);
  private readonly data = inject<MonthlySummaryData>(MAT_DIALOG_DATA);

  protected readonly monthLabel = monthFormat.format(new Date(this.data.year, this.data.month - 1, 1));

  protected readonly summary = this.resource.summary;

  protected readonly errorMessage = computed(() => {
    const error = this.summary.error();
    if (!error) return null;
    const detail = error instanceof HttpErrorResponse ? (error.error?.detail ?? error.error?.title) : null;
    return detail ?? 'The summary could not be loaded.';
  });

  protected readonly isEmpty = computed(() => {
    const summary = this.summary.value();
    return !!summary && summary.categories.length === 0;
  });

  protected readonly incomeCategories = computed(() => this.categoriesOf('Income'));
  protected readonly expenseCategories = computed(() => this.categoriesOf('Expense'));

  /** Budgets with the most exceeded first, then by name. */
  protected readonly budgets = computed(() =>
    [...(this.summary.value()?.budgets ?? [])].sort(
      (a, b) => b.exceededBy - a.exceededBy || a.categoryName.localeCompare(b.categoryName),
    ),
  );

  protected readonly topExpense = computed(() => this.summary.value()?.topExpenseCategory ?? null);

  constructor() {
    this.resource.period.set({ year: this.data.year, month: this.data.month });
  }

  protected share(category: CategoryTotalDto, total: number): string {
    return total > 0 ? percentFormat.format(category.total / total) : '–';
  }

  protected reload(): void {
    this.summary.reload();
  }

  protected print(): void {
    window.print();
  }

  private categoriesOf(type: CategoryTotalDto['type']): CategoryTotalDto[] {
    // The backend sorts the categories by total, highest first.
    return (this.summary.value()?.categories ?? []).filter((c) => c.type === type);
  }
}
