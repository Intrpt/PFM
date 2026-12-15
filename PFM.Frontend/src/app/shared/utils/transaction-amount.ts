import { TransactionDto } from '@core/models/transaction.model';

/** Absolute amount of a transaction as a number (0 if it cannot be parsed); the sign comes from its type. */
export function transactionAmount(transaction: TransactionDto): number {
  const amount = Number.parseFloat(String(transaction.amount));
  return Number.isFinite(amount) ? Math.abs(amount) : 0;
}
