import { Component, computed, inject } from '@angular/core';
import { HttpErrorResponse } from '@angular/common/http';
import { MatButtonModule } from '@angular/material/button';
import { MatChipsModule } from '@angular/material/chips';
import { MatDialog } from '@angular/material/dialog';
import { MatIconModule } from '@angular/material/icon';
import { MatMenuModule } from '@angular/material/menu';
import { CategoryApiService } from '@core/api/category-api.service';
import { BudgetHttpResource } from '@core/http-resources/budget.http-resource';
import { CategoryHttpResource } from '@core/http-resources/category.http-resource';
import { TransactionHttpResource } from '@core/http-resources/transaction.http-resource';
import { CategoryDto } from '@core/models/category.model';
import { CategoryService } from '@core/state/category.service';
import { FormatCurrencyPipe } from '@shared/pipes/format-currency.pipe';
import { CategoryDialog } from '../category-dialog/category-dialog';
import { DeleteConfirmationDialog } from '../delete-confirmation-dialog/delete-confirmation-dialog';
import {
  EditCategoryBudgetsData,
  EditCategoryBudgetsDialog,
} from '../edit-category-budgets-dialog/edit-category-budgets-dialog';

/**
 * Category chips to filter by one category, plus creating, editing and deleting categories
 * and editing their budgets. The selection lives in the global CategoryService.
 */
@Component({
  selector: 'app-category-filter',
  standalone: true,
  imports: [
    FormatCurrencyPipe,
    MatButtonModule,
    MatChipsModule,
    MatIconModule,
    MatMenuModule,
  ],
  templateUrl: './category-filter.html',
  styleUrl: './category-filter.scss',
})
export class CategoryFilter {
  private readonly categoryHttpResource = inject(CategoryHttpResource);
  private readonly budgetHttpResource = inject(BudgetHttpResource);
  private readonly transactionsHttpResource = inject(TransactionHttpResource);
  private readonly categoryApi = inject(CategoryApiService);
  private readonly dialog = inject(MatDialog);

  protected readonly categoryService = inject(CategoryService);

  protected readonly categories = computed<CategoryDto[]>(
    () => this.categoryHttpResource.categories.value() ?? [],
  );

  protected readonly categoriesLoading = computed(
    () => this.categoryHttpResource.categories.isLoading(),
  );

  /** The reload button is only offered when the categories could not be loaded. */
  protected readonly categoriesError = computed(
    () => !!this.categoryHttpResource.categories.error(),
  );

  /** Exceeded budgets of the month by category id, to mark the category chips. */
  protected readonly exceededBudgets = computed(
    () => new Map(
      (this.budgetHttpResource.budgets.value() ?? [])
        .filter(b => b.isExceeded)
        .map(b => [b.categoryId, b]),
    ),
  );

  protected reloadCategories(): void {
    this.categoryHttpResource.categories.reload();
  }

  protected openCreateCategoryDialog(): void {
    const dialogRef = this.dialog.open(CategoryDialog, {
      width: '480px',
      maxWidth: '95vw',
      data: {
        title: 'New category',
        saveButton: 'Save',
        category: null,
      },
    });

    dialogRef.afterClosed().subscribe(request => {
      if (!request) return;

      this.categoryApi.create(request).subscribe({
        next: () => {
          this.categoryHttpResource.categories.reload();
        },
        error: error => {
          console.error('Failed to create category', error);
          this.showError('New category', this.errorMessage(error));
        },
      });
    });
  }

  protected openUpdateCategoryDialog(category: CategoryDto): void {
    const dialogRef = this.dialog.open(CategoryDialog, {
      width: '480px',
      maxWidth: '95vw',
      data: {
        title: 'Edit category',
        saveButton: 'Save',
        category: category,
      },
    });

    dialogRef.afterClosed().subscribe(request => {
      if (!request) return;

      this.categoryApi.update(category.id, request).subscribe({
        next: () => {
          this.categoryHttpResource.categories.reload();
          this.transactionsHttpResource.reload(); // the list shows the category name and type (sign, totals)
          this.budgetHttpResource.budgets.reload(); // budgets show the category name and exceeded state
        },
        error: error => {
          console.error('Failed to update category', error);
          this.showError('Edit category', this.errorMessage(error));
        },
      });
    });
  }

  protected openEditBudgetsDialog(category: CategoryDto): void {
    const dialogRef = this.dialog.open<EditCategoryBudgetsDialog, EditCategoryBudgetsData, boolean>(
      EditCategoryBudgetsDialog,
      {
        width: '420px',
        maxWidth: '95vw',
        data: { categoryId: category.id, categoryName: category.name },
      },
    );

    // The dialog saves on its own; only reload when something changed.
    dialogRef.afterClosed().subscribe(changed => {
      if (!changed) return;
      this.budgetHttpResource.budgets.reload();
    });
  }

  protected openDeleteCategoryDialog(category: CategoryDto): void {
    const dialogRef = this.dialog.open(DeleteConfirmationDialog, {
      width: '400px',
      data: {
        title: 'Delete category',
        text:
          'Delete category ' + category.name + '? All transactions and budgets of this category ' +
          'will be deleted as well. This cannot be undone.',
        cancelActionText: 'No',
        approveActionText: 'Yes',
      },
    });

    dialogRef.afterClosed().subscribe(confirmed => {
      if (confirmed) {
        this.deleteCategory(category);
      }
    });
  }

  private deleteCategory(category: CategoryDto): void {
    this.categoryApi.delete(category.id).subscribe({
      next: () => {
        // Do not keep filtering by a category that no longer exists.
        if (this.categoryService.selectedId() === category.id) {
          this.categoryService.clear();
        }
        this.categoryHttpResource.categories.reload();
        this.transactionsHttpResource.reload(); // its transactions are gone (list and totals)
        this.budgetHttpResource.budgets.reload(); // its budgets are gone
      },
      error: error => {
        console.error('Failed to delete category', error);
        this.showError('Delete category', this.errorMessage(error));
      },
    });
  }

  /**
   * Readable message from a failed request: the ProblemDetails detail, else the messages of a
   * ValidationProblemDetails (automatic 400 responses have no detail), else its title.
   */
  private errorMessage(error: unknown): string {
    const fallback = 'Something went wrong. Please try again.';
    if (!(error instanceof HttpErrorResponse)) return fallback;

    const problem = error.error;
    if (typeof problem?.detail === 'string' && problem.detail) {
      return problem.detail;
    }

    const errors = problem?.errors;
    if (errors && typeof errors === 'object') {
      const messages = Object.values(errors)
        .flatMap(value => (Array.isArray(value) ? value : [value]))
        .filter((message): message is string => typeof message === 'string' && message.length > 0);
      if (messages.length > 0) return messages.join(' ');
    }

    if (typeof problem?.title === 'string' && problem.title) {
      return problem.title;
    }

    return fallback;
  }

  private showError(title: string, text: string): void {
    this.dialog.open(DeleteConfirmationDialog, {
      width: '400px',
      data: {
        title,
        text,
        cancelActionText: '',
        approveActionText: 'OK',
      },
    });
  }
}
