import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import type { CategoryDto, CategoryRequest } from '../models/category.model';
import {environment} from '../../../environments/environment';

@Injectable({ providedIn: 'root' })
export class CategoryApiService {
  private readonly http = inject(HttpClient);
  private readonly url = `${environment.apiUrl}/categories`;

  /** 201 with the created dto. 409 on duplicate name. */
  create(request: CategoryRequest): Observable<CategoryDto> {
    return this.http.post<CategoryDto>(this.url, request);
  }

  /** 204. 409 on duplicate name. */
  update(id: string, request: CategoryRequest): Observable<void> {
    return this.http.put<void>(`${this.url}/${encodeURIComponent(id)}`, request);
  }

  /** 204. 409 if the category is still in use. */
  delete(id: string): Observable<void> {
    return this.http.delete<void>(`${this.url}/${encodeURIComponent(id)}`);
  }
}
