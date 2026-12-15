import { httpResource } from '@angular/common/http';
import { Injectable } from '@angular/core';

import { environment } from '../../../environments/environment';
import { CategoryDto } from '@core/models/category.model';

@Injectable({
  providedIn: 'root'
})
export class CategoryHttpResource {

  readonly categories = httpResource<CategoryDto[]>(
    () => `${environment.apiUrl}/categories`,
    {defaultValue: []},
  );
}
