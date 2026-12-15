export interface BudgetStatusDto {
  id: string;
  categoryId: string;
  categoryName: string;
  limit: number;
  spent: number;
  remaining: number;
  isExceeded: boolean;
  exceededBy: number;
}

export interface CreateBudgetRequest {
  categoryId: string;
  year: number;
  month: number;
  amount: number;
}

export interface UpdateBudgetRequest {
  amount: number;
}

/** Query filter for GET /api/budgets. `year` and `month` should be sent together. */
export interface BudgetFilter {
  year?: number;
  month?: number;
  categoryId?: string;
}
