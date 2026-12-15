import { Component, computed, inject } from '@angular/core';
import { DatePipe } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { MatButtonModule } from '@angular/material/button';
import { MatDialog } from '@angular/material/dialog';
import { MatDividerModule } from '@angular/material/divider';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { MatListModule } from '@angular/material/list';
import { MatSnackBar } from '@angular/material/snack-bar';
import { MatTooltipModule } from '@angular/material/tooltip';
import { TransactionApiService } from '@core/api/transaction-api.service';
import { BudgetHttpResource } from '@core/http-resources/budget.http-resource';
import { CategoryHttpResource } from '@core/http-resources/category.http-resource';
import { TransactionHttpResource } from '@core/http-resources/transaction.http-resource';
import { CategoryDto, CategoryType } from '@core/models/category.model';
import { TransactionDto, TransactionRequest } from '@core/models/transaction.model';
import { MonthService } from '@core/state/month.service';
import { FormatCurrencyPipe } from '@shared/pipes/format-currency.pipe';
import { APP_LOCALE } from '@shared/utils/browser-locale';
import { transactionAmount } from '@shared/utils/transaction-amount';
import { DeleteConfirmationDialog } from '../delete-confirmation-dialog/delete-confirmation-dialog';
import {
  TransactionCreateDialog,
  TransactionCreateDialogData,
} from '../transaction-create-dialog/transaction-create-dialog';

const monthLabelFormat = new Intl.DateTimeFormat(APP_LOCALE, { month: 'long', year: 'numeric' });

/**
 * List of the transactions of the selected month with a name search and creating, editing and
 * deleting transactions. Month and category filters live in the global MonthService and CategoryService.
 */
@Component({
  selector: 'app-transaction-panel',
  standalone: true,
  imports: [
    DatePipe,
    FormatCurrencyPipe,
    MatButtonModule,
    MatDividerModule,
    MatFormFieldModule,
    MatIconModule,
    MatInputModule,
    MatListModule,
    MatTooltipModule,
  ],
  templateUrl: './transaction-panel.html',
  styleUrl: './transaction-panel.scss',
})
export class TransactionPanel {
  private readonly transactionsHttpResource = inject(TransactionHttpResource);
  private readonly categoryHttpResource = inject(CategoryHttpResource);
  private readonly budgetHttpResource = inject(BudgetHttpResource);
  private readonly transactionApi = inject(TransactionApiService);
  private readonly dialog = inject(MatDialog);
  private readonly snackBar = inject(MatSnackBar);
  private readonly monthService = inject(MonthService);

  protected readonly appLocale = APP_LOCALE;

  protected readonly transactionAmount = transactionAmount;

  protected readonly searchName = this.transactionsHttpResource.searchName.asReadonly();

  protected readonly transactions = computed<TransactionDto[]>(
    () => this.transactionsHttpResource.transactions.value() ?? [],
  );

  protected readonly categories = computed<CategoryDto[]>(
    () => this.categoryHttpResource.categories.value() ?? [],
  );

  protected readonly transactionCountLabel = computed(() => {
    const total = this.transactions().length;
    if (!total) return 'No transactions';
    return total === 1 ? '1 transaction' : `${total} transactions`;
  });

  protected onFilterChanged(value: string): void {
    this.transactionsHttpResource.searchName.set(value);
  }

  protected openCreateTransactionDialog(): void {
    this.openTransactionDialog(null).subscribe(request => {
      if (!request) return;

      this.transactionApi.create(request).subscribe({
        next: () => this.afterSave(request.date),
        error: error => this.handleError('New transaction', 'The transaction could not be created.', error),
      });
    });
  }

  protected openUpdateTransactionDialog(transaction: TransactionDto): void {
    this.openTransactionDialog(transaction).subscribe(request => {
      if (!request) return;

      this.transactionApi.update(transaction.id, request).subscribe({
        next: () => this.afterSave(request.date),
        error: error => this.handleError('Edit transaction', 'The transaction could not be saved.', error),
      });
    });
  }

  protected openDeleteTransactionDialog(transaction: TransactionDto): void {
    const dialogRef = this.dialog.open(DeleteConfirmationDialog, {
      width: '400px',
      data: {
        title: 'Delete transaction',
        text: 'Delete transaction ' + transaction.name + '?',
        cancelActionText: 'No',
        approveActionText: 'Yes',
      },
    });

    dialogRef.afterClosed().subscribe(confirmed => {
      if (!confirmed) return;

      this.transactionApi.delete(transaction.id).subscribe({
        next: () => this.reloadAfterChange(),
        error: error => this.handleError('Delete transaction', 'The transaction could not be deleted.', error),
      });
    });
  }

  /** Opens the create dialog, or the edit dialog prefilled with `transaction`. */
  private openTransactionDialog(transaction: TransactionDto | null) {
    return this.dialog
      .open<TransactionCreateDialog, TransactionCreateDialogData, TransactionRequest>(
        TransactionCreateDialog,
        {
          width: '480px',
          maxWidth: '95vw',
          data: {
            categories: this.categories(),
            transaction,
          },
        },
      )
      .afterClosed();
  }

  /**
   * Reloads everything derived from the transactions: the list (and with it the summary totals,
   * which are computed from it) and the budgets (spent amount and exceeded markers).
   */
  private reloadAfterChange(): void {
    this.transactionsHttpResource.reload();
    this.budgetHttpResource.budgets.reload(); // the spent amount of the budgets changed
  }

  /**
   * Reloads after a create/update. If the transaction's date lies outside the selected month it
   * is not in the list, so a snackbar says where it went and offers to switch to that month.
   */
  private afterSave(isoDate: string): void {
    this.reloadAfterChange();

    const [year, month] = isoDate.split('-').map(Number);
    const selected = this.monthService.selected();
    if (!year || !month || (year === selected.year && month === selected.month)) return;

    const label = monthLabelFormat.format(new Date(year, month - 1, 1));
    this.snackBar
      .open(`Saved in ${label}`, 'Show', { duration: 6000 })
      .onAction()
      .subscribe(() => this.monthService.set(year, month));
  }

  /**
   * Shows the backend's error (ProblemDetails `detail`, the messages of a ValidationProblemDetails
   * `errors` dictionary, or `title`), else `fallbackText`.
   */
  private handleError(title: string, fallbackText: string, error: unknown): void {
    console.error(`${title} failed`, error);

    this.dialog.open(DeleteConfirmationDialog, {
      width: '400px',
      data: {
        title,
        text: this.extractErrorMessage(error) ?? fallbackText,
        cancelActionText: '',
        approveActionText: 'OK',
      },
    });
  }

  private extractErrorMessage(error: unknown): string | null {
    if (!(error instanceof HttpErrorResponse)) return null;
    const body: unknown = error.error;
    if (!body || typeof body !== 'object') return null;

    const problem = body as { detail?: unknown; title?: unknown; errors?: unknown };
    if (typeof problem.detail === 'string' && problem.detail.trim()) return problem.detail;

    if (problem.errors && typeof problem.errors === 'object') {
      const messages = Object.values(problem.errors as Record<string, unknown>)
        .flatMap(value => (Array.isArray(value) ? value : [value]))
        .filter((message): message is string => typeof message === 'string' && !!message.trim());
      if (messages.length) return messages.join(' ');
    }

    if (typeof problem.title === 'string' && problem.title.trim()) return problem.title;
    return null;
  }

  protected amountPrefix(type: CategoryType): string {
    return type === 'Income' ? '+' : '−';
  }

  protected amountColor(type: CategoryType): string {
    return type === 'Income'
      ? 'var(--mat-sys-primary, #18794e)'
      : 'var(--mat-sys-error, #ba1a1a)';
  }
}
