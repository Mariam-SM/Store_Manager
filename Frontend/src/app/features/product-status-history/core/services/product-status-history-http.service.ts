import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { environment } from '../../../../../environments/environment';
import { ApiResponse } from '../../../../core/models/_common/api-response.model';
import { PaginatedResult } from '../../../../core/models/_common/paginated-result.model';
import { ProductStatusHistoryFilter } from '../models/product-status-history-filter';
import { ProductStatusHistoryResponse } from '../models/product-status-history-response';

@Injectable({ providedIn: 'root' })
export class ProductStatusHistoryHttpService {

  private http = inject(HttpClient);
  private apiUrl = environment.apiUrl;

  getProductStatusHistories(filter: ProductStatusHistoryFilter) {
    let params = new HttpParams();

    if (filter.productId)         params = params.set('productId',   filter.productId);
    if (filter.productName)       params = params.set('productName', filter.productName);
    if (filter.oldStatus != null) params = params.set('oldStatus',   filter.oldStatus);
    if (filter.newStatus != null) params = params.set('newStatus',   filter.newStatus);
    if (filter.fromDate)          params = params.set('fromDate',    filter.fromDate);
    if (filter.toDate)            params = params.set('toDate',      filter.toDate);
    if (filter.pageIndex)         params = params.set('pageIndex',   filter.pageIndex);
    if (filter.pageSize)          params = params.set('pageSize',    filter.pageSize);

    return this.http.get<ApiResponse<PaginatedResult<ProductStatusHistoryResponse>>>(
    `${this.apiUrl}/ProductStatusHistory`,
    { 
      params,
      headers: { 'X-Skip-403': 'true' }  
    }
  );
  }
}