import { HttpErrorResponse } from '@angular/common/http';
import { Component, DestroyRef, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormControl, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import {
  MAT_DIALOG_DATA,
  MatDialogActions,
  MatDialogContent,
  MatDialogRef,
  MatDialogTitle,
} from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatProgressBarModule } from '@angular/material/progress-bar';
import { BudgetApiService } from '@core/api/budget-api.service';
import { BudgetStatusDto } from '@core/models/budget.model';
import { MonthService } from '@core/state/month.service';
import { Observable } from 'rxjs';

export interface EditCategoryBudgetsData {
  categoryId: string;
  categoryName: string;
}

/**
 * Creates, changes or deletes the budget of one category for the month selected in the MonthService.
 * Saves on its own and closes with `true` when something changed, so the caller only has to reload.
 */
@Component({
  imports: [
    ReactiveFormsModule,
    MatButtonModule,
    MatDialogActions,
    MatDialogContent,
    MatDialogTitle,
    MatFormFieldModule,
    MatInputModule,
    MatProgressBarModule,
  ],
  selector: 'app-edit-category-budgets-dialog',
  styleUrl: './edit-category-budgets-dialog.scss',
  templateUrl: './edit-category-budgets-dialog.html',
})
export class EditCategoryBudgetsDialog {
  private readonly budgetApi = inject(BudgetApiService);
  private readonly dialogRef = inject(MatDialogRef<EditCategoryBudgetsDialog, boolean>);
  private readonly destroyRef = inject(DestroyRef);
  private readonly monthService = inject(MonthService);

  protected readonly data = inject<EditCategoryBudgetsData>(MAT_DIALOG_DATA);

  /** Fixed when the dialog opens, so a month change in the background doesn't move the budget. */
  protected readonly period = this.monthService.selected();
  protected readonly monthLabel = this.monthService.label();

  protected readonly loading = signal(true);
  protected readonly saving = signal(false);
  protected readonly error = signal<string | null>(null);
  /** The existing budget of this month, or null if there is none yet. */
  protected readonly budget = signal<BudgetStatusDto | null>(null);

  protected readonly amount = new FormControl<number | null>(null, [
    Validators.required,
    Validators.min(0.01),
  ]);

  constructor() {
    this.budgetApi
      .getAll({ ...this.period, categoryId: this.data.categoryId })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (budgets) => {
          const budget = budgets.find((b) => b.categoryId === this.data.categoryId) ?? null;
          this.budget.set(budget);
          if (budget) this.amount.setValue(budget.limit);
          this.loading.set(false);
        },
        error: (error) => {
          this.error.set(this.errorMessage(error, 'The budget could not be loaded.'));
          this.loading.set(false);
        },
      });
  }

  protected save(): void {
    if (this.amount.invalid || this.amount.value == null) {
      this.amount.markAsTouched();
      return;
    }

    const amount = this.amount.value;
    const budget = this.budget();
    const request: Observable<unknown> = budget
      ? this.budgetApi.update(budget.id, { amount })
      : this.budgetApi.create({ categoryId: this.data.categoryId, ...this.period, amount });

    this.run(request, 'The budget could not be saved.');
  }

  protected delete(): void {
    const budget = this.budget();
    if (!budget) return;
    this.run(this.budgetApi.delete(budget.id), 'The budget could not be deleted.');
  }

  protected cancel(): void {
    this.dialogRef.close(false);
  }

  private run(request: Observable<unknown>, fallbackMessage: string): void {
    this.saving.set(true);
    this.error.set(null);

    request.pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: () => this.dialogRef.close(true),
      error: (error) => {
        this.error.set(this.errorMessage(error, fallbackMessage));
        this.saving.set(false);
      },
    });
  }

  /** Uses the problem-details text from the backend (e.g. "only expense categories…") if there is one. */
  private errorMessage(error: unknown, fallback: string): string {
    if (error instanceof HttpErrorResponse) {
      return error.error?.detail ?? error.error?.title ?? fallback;
    }
    return fallback;
  }
}
