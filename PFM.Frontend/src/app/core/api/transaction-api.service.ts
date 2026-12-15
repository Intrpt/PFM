import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import type { TransactionDto, TransactionRequest } from '../models/transaction.model';
import {environment} from '../../../environments/environment';


@Injectable({ providedIn: 'root' })
export class TransactionApiService {
  private readonly http = inject(HttpClient);
  private readonly url = `${environment.apiUrl}/transactions`;

  /** 201 with the created dto. */
  create(request: TransactionRequest): Observable<TransactionDto> {
    return this.http.post<TransactionDto>(this.url, request);
  }

  /** 204. Replaces all fields. 404 if the transaction does not exist. */
  update(id: string, request: TransactionRequest): Observable<void> {
    return this.http.put<void>(`${this.url}/${encodeURIComponent(id)}`, request);
  }

  /** 204. 404 if the transaction does not exist. */
  delete(id: string): Observable<void> {
    return this.http.delete<void>(`${this.url}/${encodeURIComponent(id)}`);
  }
}
