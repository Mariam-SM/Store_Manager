import { Injectable, inject } from '@angular/core';
import { map } from 'rxjs';
import { PaginatedResult } from '../../../../core/models/_common/paginated-result.model';
import { ErrorHandlerService } from '../../../../core/services/error-handler';
import { ProductStatusHistoryHttpService } from './product-status-history-http.service';
import { ProductStatusHistoryResponse } from '../models/product-status-history-response';
import { ProductStatusHistoryFilter } from '../models/product-status-history-filter';

@Injectable({ providedIn: 'root' })
export class ProductStatusHistoryService {

  private historyHttpService = inject(ProductStatusHistoryHttpService);
  private errorHandler = inject(ErrorHandlerService);

  getProductStatusHistories(filter: ProductStatusHistoryFilter) {
    return this.historyHttpService.getProductStatusHistories(filter).pipe(
      map(response => {
        if (!this.errorHandler.isValidResponse(response)) {
          throw response;
        }
        return response.value as PaginatedResult<ProductStatusHistoryResponse>;
      })
    );
  }
}