import type { BudgetStatusDto } from './budget.model';
import type { CategoryType } from './category.model';

export interface CategoryTotalDto {
  categoryId: string;
  name: string;
  type: CategoryType;
  total: number;
}

export interface MonthlySummaryDto {
  totalIncome: number;
  totalExpenses: number;
  balance: number;
  categories: CategoryTotalDto[];
  budgets: BudgetStatusDto[];
  topExpenseCategory: CategoryTotalDto | null;
}
