import { computed, DestroyRef, inject, Injectable, signal } from '@angular/core';
import { NavigationEnd, Router } from '@angular/router';
import { filter } from 'rxjs';
import { APP_LOCALE } from '@shared/utils/browser-locale';

export interface YearMonth {
  year: number;
  /** 1-12 */
  month: number;
}

/** Smallest selectable year (same range as the backend's MonthPeriod). */
export const MIN_YEAR = 2000;

/** Largest selectable year (same range as the backend's MonthPeriod). */
export const MAX_YEAR = 2100;

/** Whether the year is within the range the backend accepts. */
export function isValidYear(year: number): boolean {
  return Number.isInteger(year) && year >= MIN_YEAR && year <= MAX_YEAR;
}

/** Whether year and month (1-12) are within the range the backend accepts. */
export function isValidYearMonth({ year, month }: YearMonth): boolean {
  return isValidYear(year) && Number.isInteger(month) && month >= 1 && month <= 12;
}

/** Name of the query parameter holding the selected month (`?month=YYYY-MM`). */
const MONTH_QUERY_PARAM = 'month';

const labelFormat = new Intl.DateTimeFormat(APP_LOCALE, { month: 'long', year: 'numeric' });

function currentMonth(): YearMonth {
  const now = new Date();
  return { year: now.getFullYear(), month: now.getMonth() + 1 };
}

/**
 * Normalizes overflowing months, e.g. {2025, 13} -> {2026, 1},
 * and clamps the result to MIN_YEAR-01 ... MAX_YEAR-12.
 */
function normalize(year: number, month: number): YearMonth {
  const min = MIN_YEAR * 12;
  const max = MAX_YEAR * 12 + 11;
  const index = Math.min(max, Math.max(min, year * 12 + (month - 1)));
  return { year: Math.floor(index / 12), month: (index % 12) + 1 };
}

function toMonthParam({ year, month }: YearMonth): string {
  return `${year}-${String(month).padStart(2, '0')}`;
}

function parseMonthParam(value: string | null | undefined): YearMonth | null {
  const match = /^(\d{4})-(\d{2})$/.exec(value ?? '');
  if (!match) return null;
  const parsed = { year: Number(match[1]), month: Number(match[2]) };
  return isValidYearMonth(parsed) ? parsed : null;
}

/**
 * Global "selected month" state. The URL (`?month=YYYY-MM`) is the source of truth:
 * the signal is read from the router after every navigation (missing/invalid -> current month;
 * an invalid value is also replaced in the URL),
 * and every change is written back via `router.navigate` with `queryParamsHandling: 'merge'`.
 */
@Injectable({ providedIn: 'root' })
export class MonthService {
  private readonly router = inject(Router);

  private readonly _selected = signal<YearMonth>(currentMonth(), {
    equal: (a, b) => a.year === b.year && a.month === b.month,
  });

  /** The selected month, e.g. `{ year: 2025, month: 3 }`. */
  readonly selected = this._selected.asReadonly();

  /** Human-readable English label, e.g. "March 2025". */
  readonly label = computed(() => {
    const { year, month } = this._selected();
    return labelFormat.format(new Date(year, month - 1, 1));
  });

  constructor() {
    this.syncFromUrl();
    const subscription = this.router.events
      .pipe(filter((e) => e instanceof NavigationEnd))
      .subscribe(() => this.syncFromUrl());
    inject(DestroyRef).onDestroy(() => subscription.unsubscribe());
  }

  /**
   * `month` is 1-based; overflow is normalized (month 13 -> January next year)
   * and the result is clamped to MIN_YEAR ... MAX_YEAR.
   */
  set(year: number, month: number): void {
    const value = normalize(year, month);
    this._selected.set(value);
    void this.router.navigate([], {
      queryParams: { [MONTH_QUERY_PARAM]: toMonthParam(value) },
      queryParamsHandling: 'merge',
    });
  }

  private syncFromUrl(): void {
    const raw = this.router.parseUrl(this.router.url).queryParamMap.get(MONTH_QUERY_PARAM);
    const parsed = parseMonthParam(raw);
    this._selected.set(parsed ?? currentMonth());

    // Invalid value (e.g. ?month=1999-03 or ?month=2025-13): don't keep it in the URL.
    if (raw != null && !parsed) {
      void this.router.navigate([], {
        queryParams: { [MONTH_QUERY_PARAM]: toMonthParam(this._selected()) },
        queryParamsHandling: 'merge',
        replaceUrl: true,
      });
    }
  }
}
