import { Injectable } from "@angular/core";
import { ApiResponse } from "../../../../core/models/_common/api-response.model";
import { PaginatedResult } from "../../../../core/models/_common/paginated-result.model";
import { BaseHttpService } from "../../../../core/services/_baseHttpService/base-http-service";
import { CreateProductRequest } from "../models/create-product-request";
import { Product } from "../models/product.model";
import { ProductFilter } from "../models/product-filter";
import { HttpParams } from "@angular/common/http";


@Injectable({ providedIn: 'root' })
export class ProductHttpService extends BaseHttpService {

  addProduct(request: CreateProductRequest) {
    return this.post<ApiResponse<void>>('products', request);
  }

  getProducts(filter: ProductFilter) {
      const params = this.buildParams(filter);
      // map product Status number to string in the response

      return this.get<ApiResponse<PaginatedResult<Product>>>('products', { params });
    }

  private buildParams(filter: ProductFilter): HttpParams {
    let params = new HttpParams()
      .set('pageIndex', filter.pageIndex.toString())
      .set('pageSize', filter.pageSize.toString());

    // if (filter.id)               params = params.set('id', filter.id);
    if (filter.name)             params = params.set('name', filter.name);
    if (filter.description)      params = params.set('description', filter.description);
    if (filter.status != null)   params = params.set('status', filter.status.toString());
    if (filter.price != null)    params = params.set('price', filter.price.toString());
    if (filter.quantity != null) params = params.set('quantity', filter.quantity.toString());

    return params;
  }  

  changeProductStatus(productId: string, newStatus: number) {
    return this.patch<ApiResponse<void>>(`products/${productId}/change-status`, { NewStatus: newStatus });
  }

  deleteProduct(productId: string) {
    return this.delete<ApiResponse<void>>(`products/${productId}`);
  }

  getProductById(productId: string) {
    return this.get<ApiResponse<Product>>(`products/${productId}`);
  }
}