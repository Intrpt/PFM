import { HttpParams } from '@angular/common/http';

type ParamValue = string | number | boolean | null | undefined;

/** Builds HttpParams, skipping `undefined`, `null` and empty-string values. */
export function toHttpParams(source?: object | null): HttpParams {
  let params = new HttpParams();
  if (!source) return params;
  for (const [key, value] of Object.entries(source) as [string, ParamValue][]) {
    if (value === undefined || value === null || value === '') continue;
    params = params.set(key, String(value));
  }
  return params;
}
