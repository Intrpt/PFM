import { Routes } from '@angular/router';
import { TransactionsPage } from './pages/transactions-page/transactions-page';

/**
 * Single page app: one route. The router stays because MonthService and CategoryService keep
 * their state in the query params (?month=…&category=…). Any other path (e.g. old /transactions
 * bookmarks) redirects to the root.
 */
export const routes: Routes = [
  { path: '', title: 'Transactions', component: TransactionsPage },
  { path: '**', redirectTo: '' },
];
