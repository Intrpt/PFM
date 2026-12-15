import { Pipe, PipeTransform } from '@angular/core';

import { APP_LOCALE } from '../utils/browser-locale';

const formats = new Map<string, Intl.NumberFormat>();

/**
 * Formats an amount as currency in the app locale (en-US), e.g. `1234.5 | formatCurrency` → "€1,234.50".
 * Currency defaults to EUR.
 */
@Pipe({ name: 'formatCurrency' })
export class FormatCurrencyPipe implements PipeTransform {
  transform(amount: number | null | undefined, currency = 'EUR'): string {
    if (amount == null || !Number.isFinite(amount)) return '';

    let format = formats.get(currency);
    if (!format) {
      format = new Intl.NumberFormat(APP_LOCALE, { style: 'currency', currency });
      formats.set(currency, format);
    }
    return format.format(amount);
  }
}
