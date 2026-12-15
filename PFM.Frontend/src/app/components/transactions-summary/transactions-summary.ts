import { Component, computed, inject } from '@angular/core';
import { MatIconModule } from '@angular/material/icon';
import { BudgetHttpResource } from '@core/http-resources/budget.http-resource';
import { resourceErrorMessage, resourceValueOr } from '@core/http-resources/resource-state';
import { TransactionHttpResource } from '@core/http-resources/transaction.http-resource';
import { BudgetStatusDto } from '@core/models/budget.model';
import { TransactionDto } from '@core/models/transaction.model';
import { CategoryService } from '@core/state/category.service';
import { FormatCurrencyPipe } from '@shared/pipes/format-currency.pipe';
import { transactionAmount } from '@shared/utils/transaction-amount';

/**
 * Monthly totals (income, expenses with the budget of the selected category, balance)
 * and an alert when that budget is exceeded. The totals cover the selected month and category,
 * but not the search text of the list, so they match the budget's spent amount.
 */
@Component({
  selector: 'app-transactions-summary',
  standalone: true,
  imports: [FormatCurrencyPipe, MatIconModule],
  templateUrl: './transactions-summary.html',
  styleUrl: './transactions-summary.scss',
})
export class TransactionsSummary {
  private readonly transactionsHttpResource = inject(TransactionHttpResource);
  private readonly budgetHttpResource = inject(BudgetHttpResource);
  private readonly categoryService = inject(CategoryService);

  private readonly transactions = computed<TransactionDto[]>(() =>
    resourceValueOr(this.transactionsHttpResource.totalsTransactions(), []),
  );

  private readonly budgets = computed<BudgetStatusDto[]>(() =>
    resourceValueOr(this.budgetHttpResource.budgets, []),
  );

  /** Shown instead of the totals when the transactions or budgets could not be loaded. */
  protected readonly errorMessage = computed(
    () =>
      resourceErrorMessage(
        this.transactionsHttpResource.totalsTransactions(),
        'The transactions could not be loaded.',
      ) ?? resourceErrorMessage(this.budgetHttpResource.budgets, 'The budgets could not be loaded.'),
  );

  /** Budget of the selected category in the selected month, if it has one. */
  protected readonly budget = computed<BudgetStatusDto | undefined>(() => {
    const categoryId = this.categoryService.selectedId();
    return categoryId ? this.budgets().find(b => b.categoryId === categoryId) : undefined;
  });

  protected readonly monthlyTotals = computed(() => {
    // The backend already filters the transactions by the selected month and category.
    return this.transactions().reduce(
      (totals, transaction) => {
        const amount = transactionAmount(transaction);

        if (transaction.type === 'Income') {
          totals.income += amount;
        } else if (transaction.type === 'Expense') {
          totals.expense += amount;
        }

        return totals;
      },
      { income: 0, expense: 0 },
    );
  });

  protected readonly monthlyBalance = computed(
    () => this.monthlyTotals().income - this.monthlyTotals().expense,
  );
}
