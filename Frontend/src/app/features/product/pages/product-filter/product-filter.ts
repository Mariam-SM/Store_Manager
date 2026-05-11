// product-filter.component.ts
import { ChangeDetectionStrategy, Component, output } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ProductFilter } from '../../core/models/product-filter';
import { ProductStatus } from '../../core/models/product-status.enum';

@Component({
  selector: 'app-product-filter',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './product-filter.html',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class ProductFilterComponent {
  filtersChanged = output<Partial<ProductFilter>>();

  filters: Partial<ProductFilter> = {};

   statuses = Object.entries(ProductStatus)
    .filter(([, value]) => typeof value === 'number')
    .map(([key, value]) => ({
      label: key.replace(/([A-Z])/g, ' $1').trim(),
      value: value as number
    }));

  apply() {
    this.filtersChanged.emit({ ...this.filters });
  }

  reset() {
    this.filters = {};
    this.filtersChanged.emit({});
  }
}