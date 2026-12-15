import { httpResource } from '@angular/common/http';
import { Injectable, signal } from '@angular/core';

import { environment } from '../../../environments/environment';
import { MonthlySummaryDto } from '@core/models/summary.model';
import { YearMonth } from '@core/state/month.service';

/**
 * Monthly summary (GET /summaries/{year}/{month}) for an explicitly set period.
 * Not provided in root: provide it where it is needed (e.g. the summary dialog), so it only
 * loads while that component is alive and keeps the month it was opened for.
 */
@Injectable()
export class SummaryHttpResource {
  /** The month to load; nothing is requested while it is null. */
  readonly period = signal<YearMonth | null>(null);

  readonly summary = httpResource<MonthlySummaryDto>(() => {
    const period = this.period();
    if (!period) return undefined;

    return { url: `${environment.apiUrl}/summaries/${period.year}/${period.month}` };
  });
}
