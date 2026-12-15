import { httpResource } from '@angular/common/http';
import {inject, Injectable} from '@angular/core';

import { environment } from '../../../environments/environment';
import { BudgetStatusDto } from '@core/models/budget.model';
import { MonthService } from '@core/state/month.service';

@Injectable({
  providedIn: 'root'
})
export class BudgetHttpResource {

  private readonly monthService = inject(MonthService);

  /**
   * All budgets of the selected month, unfiltered by category: the list needs every one of them
   * to mark the category chips whose budget is exceeded, even while one category is selected.
   */
  readonly budgets = httpResource<BudgetStatusDto[]>(() => {
    const { year, month } = this.monthService.selected();

    return {
      url: `${environment.apiUrl}/budgets`,
      params: { Year: year, Month: month },
    };
  }, {defaultValue: []});
}
