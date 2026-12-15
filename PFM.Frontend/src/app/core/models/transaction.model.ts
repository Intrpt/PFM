import type { CategoryType } from './category.model';

export interface TransactionDto {
  id: string;
  name: string;
  /** ISO date `YYYY-MM-DD`. */
  date: string;
  /** Always > 0; the sign is implied by `type`. */
  amount: number;
  categoryId: string;
  categoryName: string;
  type: CategoryType;
}

/** Used for both create (POST) and update (PUT replaces all fields). */
export interface TransactionRequest {
  name: string;
  /** ISO date `YYYY-MM-DD`. */
  date: string;
  amount: number;
  categoryId: string;
}
