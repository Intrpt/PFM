import { Component } from '@angular/core';
import { CategoryFilter } from '../../components/category-filter/category-filter';
import { MonthFilter } from '../../components/month-filter/month-filter';
import { TransactionPanel } from '../../components/transaction-panel/transaction-panel';
import { TransactionsSummary } from '../../components/transactions-summary/transactions-summary';

/**
 * The app's only page: month and category filters, the monthly totals and the transaction list.
 * The filters live in the global MonthService and CategoryService, so the parts share no state here.
 */
@Component({
  selector: 'app-transactions-page',
  imports: [CategoryFilter, MonthFilter, TransactionPanel, TransactionsSummary],
  templateUrl: './transactions-page.html',
  styleUrl: './transactions-page.scss',
})
export class TransactionsPage {}
