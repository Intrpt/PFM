import { httpResource, HttpResourceRef } from '@angular/common/http';
import { computed, inject, Injectable, signal } from '@angular/core';

import { environment } from '../../../environments/environment';
import { TransactionDto } from '@core/models/transaction.model';
import { CategoryService } from '@core/state/category.service';
import { MonthService } from '@core/state/month.service';

@Injectable({
  providedIn: 'root'
})
export class TransactionHttpResource {
  private readonly monthService = inject(MonthService);
  private readonly categoryService = inject(CategoryService);

  readonly searchName = signal('');

  /** Transactions of the selected month and category, filtered by the search text (the list). */
  readonly transactions = httpResource<TransactionDto[]>(() => {
    const { year, month } = this.monthService.selected();

    const categoryId = this.categoryService.selectedId();

    let params = {
      Year: year,
      Month: month,
      Name: this.searchName().trim(),
      ...((categoryId != null && {CategoryId: categoryId}))
    }

    return {
      url: `${environment.apiUrl}/transactions`,
      params: params
    };
  }, {defaultValue: []});

  /**
   * Transactions of the selected month and category WITHOUT the search text.
   * Only requested while a search text is set; otherwise it would duplicate `transactions`.
   */
  private readonly unsearchedTransactions = httpResource<TransactionDto[]>(() => {
    if (!this.searchName().trim()) return undefined;

    const { year, month } = this.monthService.selected();
    const categoryId = this.categoryService.selectedId();

    return {
      url: `${environment.apiUrl}/transactions`,
      params: {
        Year: year,
        Month: month,
        ...((categoryId != null && {CategoryId: categoryId}))
      }
    };
  }, {defaultValue: []});

  /**
   * Basis for the monthly totals: the selected month and category, independent of the search text
   * (so the totals match the budget's spent amount).
   */
  readonly totalsTransactions = computed<HttpResourceRef<TransactionDto[]>>(() =>
    this.searchName().trim() ? this.unsearchedTransactions : this.transactions,
  );

  /** Reloads the list and the totals, e.g. after creating, editing or deleting a transaction. */
  reload(): void {
    this.transactions.reload();
    this.unsearchedTransactions.reload();
  }
}
