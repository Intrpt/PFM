import { HttpErrorResponse } from '@angular/common/http';
import { Resource } from '@angular/core';

/**
 * The resource's value, or `fallback` while it has none.
 * `value()` throws in the error state (even with a `defaultValue`), so read it only via `hasValue()`.
 */
export function resourceValueOr<T, F>(resource: Resource<T>, fallback: F): T | F {
  return resource.hasValue() ? resource.value() : fallback;
}

/**
 * A user-facing message for a resource in the error state, or null when it has no error.
 * Prefers the ProblemDetails `detail`/`title` sent by the backend, else `fallback`.
 */
export function resourceErrorMessage(resource: Resource<unknown>, fallback: string): string | null {
  const error = resource.error();
  if (!error) return null;
  const problem = error instanceof HttpErrorResponse ? error.error : null;
  return problem?.detail ?? problem?.title ?? fallback;
}
