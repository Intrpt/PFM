import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import type {
  BudgetFilter,
  BudgetStatusDto,
  CreateBudgetRequest,
  UpdateBudgetRequest,
} from '../models/budget.model';
import { toHttpParams } from './http-params';
import { environment } from '../../../environments/environment';

@Injectable({ providedIn: 'root' })
export class BudgetApiService {
  private readonly http = inject(HttpClient);
  private readonly url = `${environment.apiUrl}/budgets`;

  getAll(filter?: BudgetFilter): Observable<BudgetStatusDto[]> {
    return this.http.get<BudgetStatusDto[]>(this.url, { params: toHttpParams(filter) });
  }

  /** 201 with the created dto. 400 if the category isn't an Expense; 409 if one exists for category+month. */
  create(request: CreateBudgetRequest): Observable<BudgetStatusDto> {
    return this.http.post<BudgetStatusDto>(this.url, request);
  }

  /** 204. */
  update(id: string, request: UpdateBudgetRequest): Observable<void> {
    return this.http.put<void>(`${this.url}/${encodeURIComponent(id)}`, request);
  }

  /** 204. */
  delete(id: string): Observable<void> {
    return this.http.delete<void>(`${this.url}/${encodeURIComponent(id)}`);
  }
}
