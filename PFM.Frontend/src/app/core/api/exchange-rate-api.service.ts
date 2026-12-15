import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { map, Observable, shareReplay } from 'rxjs';
import { todayLocalIsoDate } from '@shared/utils/local-date';

/** Public exchange-rate API (https://frankfurter.dev). No key needed, CORS enabled. */
const FRANKFURTER_BASE = 'https://api.frankfurter.dev/v2';

interface ExchangeRate {
  /** ISO date of the rate actually used; may be earlier than the requested date (weekends, holidays). */
  date: string;
  rate: number;
}

export interface CurrencyOption {
  code: string;
  name: string;
}

interface FrankfurterCurrency {
  iso_code: string;
  name: string;
  type: string;
}

@Injectable({ providedIn: 'root' })
export class ExchangeRateApiService {
  private readonly http = inject(HttpClient);

  private readonly currencies$ = this.http
    .get<FrankfurterCurrency[]>(`${FRANKFURTER_BASE}/currencies`)
    .pipe(
      map((list) =>
        list
          .filter((c) => c.type === 'currency')
          .map((c) => ({ code: c.iso_code, name: c.name }))
          .sort((a, b) => a.code.localeCompare(b.code)),
      ),
      shareReplay(1),
    );

  /** All fiat currencies, sorted by code. Cached after the first call. */
  getCurrencies(): Observable<CurrencyOption[]> {
    return this.currencies$;
  }

  /**
   * Rate to convert `currency` into EUR on `date` (ISO `YYYY-MM-DD`).
   * Future dates are clamped to today, because the API has no rates for them.
   */
  getRateToEur(currency: string, date: string): Observable<ExchangeRate> {
    const today = todayLocalIsoDate();
    const effectiveDate = date > today ? today : date;
    return this.http.get<ExchangeRate>(
      `${FRANKFURTER_BASE}/rate/${encodeURIComponent(currency)}/EUR`,
      { params: { date: effectiveDate } },
    );
  }
}
