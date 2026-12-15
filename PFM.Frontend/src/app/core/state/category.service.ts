import { DestroyRef, inject, Injectable, signal } from '@angular/core';
import { NavigationEnd, Router } from '@angular/router';
import { filter } from 'rxjs';

/** Name of the query parameter holding the selected category (`?category=<id>`). */
const CATEGORY_QUERY_PARAM = 'category';

/**
 * Global "selected category" state, the category filter next to the month filter.
 * Like the MonthService, the URL (`?category=<id>`) is the source of truth: the signal is read
 * from the router after every navigation (missing -> no category), and every change is written
 * back via `router.navigate` with `queryParamsHandling: 'merge'`.
 */
@Injectable({ providedIn: 'root' })
export class CategoryService {
  private readonly router = inject(Router);

  private readonly _selectedId = signal<string | null>(null);

  /** Id of the selected category, or `null` when all categories are shown. */
  readonly selectedId = this._selectedId.asReadonly();

  constructor() {
    this.syncFromUrl();
    const subscription = this.router.events
      .pipe(filter((e) => e instanceof NavigationEnd))
      .subscribe(() => this.syncFromUrl());
    inject(DestroyRef).onDestroy(() => subscription.unsubscribe());
  }

  /** Selects the category, or clears the selection with `null`. */
  set(categoryId: string | null): void {
    this._selectedId.set(categoryId);
    void this.router.navigate([], {
      // null removes the parameter from the URL
      queryParams: { [CATEGORY_QUERY_PARAM]: categoryId },
      queryParamsHandling: 'merge',
    });
  }

  /** Selects the category, or clears the selection if it is already selected. */
  toggle(categoryId: string): void {
    this.set(this._selectedId() === categoryId ? null : categoryId);
  }

  clear(): void {
    this.set(null);
  }

  private syncFromUrl(): void {
    const raw = this.router.parseUrl(this.router.url).queryParamMap.get(CATEGORY_QUERY_PARAM);
    this._selectedId.set(raw || null);
  }
}
