/**
 * Local-time date helpers. `Date.toISOString()` uses UTC, which yields the previous day shortly
 * after local midnight (e.g. between 00:00 and 02:00 in CEST), so it must not be used for
 * calendar dates.
 */

/** Formats `date` as `YYYY-MM-DD` in local time. */
export function toLocalIsoDate(date: Date): string {
  const year = date.getFullYear();
  const month = String(date.getMonth() + 1).padStart(2, '0');
  const day = String(date.getDate()).padStart(2, '0');
  return `${year}-${month}-${day}`;
}

/** Today's local date as `YYYY-MM-DD`. */
export function todayLocalIsoDate(): string {
  return toLocalIsoDate(new Date());
}
