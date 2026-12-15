import { Component, computed, inject, signal } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MatDialog } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatTooltipModule } from '@angular/material/tooltip';
import { isValidYear, MAX_YEAR, MIN_YEAR, MonthService } from '@core/state/month.service';
import {
  MONTHLY_SUMMARY_PANEL_CLASS,
  MonthlySummaryData,
  MonthlySummaryDialog,
} from '../monthly-summary-dialog/monthly-summary-dialog';

/**
 * Month and year selection, plus printing the monthly summary of the selected month.
 * The selection lives in the global MonthService.
 */
@Component({
  selector: 'app-month-filter',
  standalone: true,
  imports: [
    MatButtonModule,
    MatFormFieldModule,
    MatIconModule,
    MatInputModule,
    MatSelectModule,
    MatTooltipModule,
  ],
  templateUrl: './month-filter.html',
  styleUrl: './month-filter.scss',
})
export class MonthFilter {
  private readonly monthService = inject(MonthService);
  private readonly dialog = inject(MatDialog);

  protected readonly months = [
    { value: 1, label: 'January' },
    { value: 2, label: 'February' },
    { value: 3, label: 'March' },
    { value: 4, label: 'April' },
    { value: 5, label: 'May' },
    { value: 6, label: 'June' },
    { value: 7, label: 'July' },
    { value: 8, label: 'August' },
    { value: 9, label: 'September' },
    { value: 10, label: 'October' },
    { value: 11, label: 'November' },
    { value: 12, label: 'December' },
  ];

  // The MonthService is the single source of the selected month: the http resources load
  // transactions and budgets for it, so the list and the totals always show the same month.
  protected readonly selectedMonth = computed(() => this.monthService.selected().month);
  protected readonly selectedYear = computed(() => String(this.monthService.selected().year));

  protected readonly minYear = MIN_YEAR;
  protected readonly maxYear = MAX_YEAR;

  /** Set while the typed year is complete but outside MIN_YEAR ... MAX_YEAR. */
  protected readonly yearInvalid = signal(false);

  protected onMonthChanged(month: number): void {
    this.monthService.set(this.monthService.selected().year, month);
  }

  protected onYearInput(event: Event): void {
    const value = (event.target as HTMLInputElement).value.trim();
    // Only switch once a full year is typed, not on every keystroke ("2", "20", ...).
    if (value.length < 4) {
      this.yearInvalid.set(false);
      return;
    }

    const year = Number(value);
    const valid = /^\d{4}$/.test(value) && isValidYear(year);
    this.yearInvalid.set(!valid);
    if (!valid) return;

    this.monthService.set(year, this.monthService.selected().month);
  }

  /** Leaving the field with an incomplete or invalid year restores the selected year. */
  protected onYearBlur(event: Event): void {
    const input = event.target as HTMLInputElement;
    if (input.value.trim() !== this.selectedYear()) {
      input.value = this.selectedYear();
    }
    this.yearInvalid.set(false);
  }

  protected openMonthlySummaryDialog(): void {
    this.dialog.open<MonthlySummaryDialog, MonthlySummaryData>(MonthlySummaryDialog, {
      width: '720px',
      maxWidth: '95vw',
      panelClass: MONTHLY_SUMMARY_PANEL_CLASS,
      data: { ...this.monthService.selected() },
    });
  }
}
