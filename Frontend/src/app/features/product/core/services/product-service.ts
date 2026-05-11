import { Injectable, inject } from '@angular/core';
import { map } from 'rxjs';
import { PaginatedResult } from '../../../../core/models/_common/paginated-result.model';
import { ErrorHandlerService } from '../../../../core/services/error-handler';
import { CreateProductRequest } from '../models/create-product-request';
import { Product } from '../models/product.model';
import { ProductHttpService } from './product-http-service';
import { ApiResponse } from '../../../../core/models/_common/api-response.model';
import { ProductFilter } from '../models/product-filter';

@Injectable({ providedIn: 'root' })
export class ProductService {

  private productHttpService = inject(ProductHttpService);
  private errorHandler = inject(ErrorHandlerService);

  getProducts(filter: ProductFilter) {
    return this.productHttpService.getProducts(filter).pipe(
      map(response => {
        if (!this.errorHandler.isValidResponse(response)) {
          throw response;
        }
        return response.value as PaginatedResult<Product>;
      })
    );
  }

  createProduct(product: CreateProductRequest) {
    return this.productHttpService.addProduct(product).pipe(
      map(response => {
        if (!this.errorHandler.isValidResponse(response)) {
          throw response;
        }
        return response;
      })
    );
  }

  changeProductStatus(productId: string, newStatus: number) {
    return this.productHttpService.changeProductStatus(productId, newStatus).pipe(
      map(response => {
        if (!this.errorHandler.isValidResponse(response)) {
          throw response;
        }
        return response;
      })
    );
  }

  deleteProduct(productId: string) {
    return this.productHttpService.deleteProduct(productId).pipe(
      map(response => {
        if (!this.errorHandler.isValidResponse(response)) {
          throw response;
        }
        return response.isSuccess;
      })
    );
  }

  getProductById(productId: string) {
    return this.productHttpService.getProductById(productId).pipe(
      map(response => {
        if (!this.errorHandler.isValidResponse(response)) {
          throw response;
        }
        return response.value as Product;
      })
    );
  }
}