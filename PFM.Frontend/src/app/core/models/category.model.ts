export type CategoryType = 'Income' | 'Expense';

export interface CategoryDto {
  id: string;
  name: string;
  type: CategoryType;
}

/** Used for both create (POST) and update (PUT). */
export interface CategoryRequest {
  name: string;
  type: CategoryType;
}
