import { Pipe, PipeTransform } from '@angular/core';
import { ProductStatus } from '../models/product-status.enum';

@Pipe({ name: 'productStatus', standalone: true })
export class ProductStatusPipe implements PipeTransform {
  transform(value: number): string {
    switch (value) {
      case ProductStatus.Available:    return 'Available';
      case ProductStatus.OutOfStock:   return 'Out of Stock';
      case ProductStatus.Discontinued: return 'Discontinued';
      case ProductStatus.PreOrder:     return 'Pre-Order';
      case ProductStatus.BackOrder:    return 'Back Order';
      case ProductStatus.Draft:        return 'Draft';
      default:                         return 'Unknown';
    }
  }
}