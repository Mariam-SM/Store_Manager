import { DatePipe, DecimalPipe } from '@angular/common';
import { ChangeDetectionStrategy, Component, inject, OnInit, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { FormsModule } from '@angular/forms';

import { Product } from '../../core/models/product.model';
import { ProductStatus } from '../../core/models/product-status.enum';
import { AlertService } from '../../../../core/services/alert-service';
import { ConfirmDialogService } from '../../../../core/services/confirm-dialog-service';
import { AuthService } from '../../../auth/core/services/auth.service';
import { ProductService } from '../../core/services/product-service';
import { ProductFilter } from '../../core/models/product-filter';
import { PaginationComponent } from '../../../../shared/components/pagination/pagination-component';
import { ProductFilterComponent } from '../product-filter/product-filter';

@Component({
  selector: 'app-products-list',
  standalone: true,
  imports: [
    RouterLink,
    DatePipe,
    PaginationComponent,
    ProductFilterComponent,
    FormsModule,
    DecimalPipe
  ],
  templateUrl: './products-list.component.html',
  styleUrl: './products-list.component.scss',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class ProductsListComponent implements OnInit {

  products      = signal<Product[]>([]);
  totalCount    = signal<number>(0);
  pageIndex     = signal<number>(1);
  loading       = signal(false);
  activeFilters = signal<Partial<ProductFilter>>({});

  statuses = Object.entries(ProductStatus)
    .filter(([, value]) => typeof value === 'number')
    .map(([key, value]) => ({
      label: key.replace(/([A-Z])/g, ' $1').trim(),
      value: value as number
    }));

  constructor(
    private authService: AuthService,
    private productService: ProductService,
    private alertService: AlertService,
    private confirmDialog: ConfirmDialogService
  ) {}

  ngOnInit(): void {
    this.loadProducts();
  }

  loadProducts(pageIndex: number = 1): void {
    this.loading.set(true);
    this.pageIndex.set(pageIndex);

    const filter: ProductFilter = {
      ...this.activeFilters(),
      pageIndex,
      pageSize: 10
    };

    this.productService.getProducts(filter).subscribe({
      next: (res) => {
        this.products.set(res.items);
        this.totalCount.set(res.totalCount);
        this.loading.set(false);
      },
      error: () => this.loading.set(false)
    });
  }

  onFiltersChanged(filters: Partial<ProductFilter>): void {
    this.activeFilters.set(filters);
    this.loadProducts(1);
  }

  onChangeStatus(product: Product, newStatus: number): void {

  const currentStatus = product.status;

  if (newStatus === currentStatus) {
    this.alertService.showError('Same status selected');
    return;
  }

  this.products.update(list =>
    list.map(p =>
      p.productId === product.productId
        ? { ...p, status: currentStatus }
        : p
    )
  );

  this.confirmDialog.confirm({
    title: 'Change Product Status',
    message: 'Are you sure you want to change the product status?',
    confirmText: 'Yes, change',
    cancelText: 'Cancel'
  }).subscribe(confirmed => {

    if (!confirmed) return;

    this.productService.changeProductStatus(product.productId, newStatus).subscribe({

      next: () => {
        this.alertService.showSuccess('Product status changed successfully');

        this.products.update(list =>
          list.map(p =>
            p.productId === product.productId
              ? { ...p, status: newStatus }
              : p
          )
        );
      },

      error: () => {
        this.alertService.showError('Failed to change product status');
      }
    });

  });
}

  onDeleteProduct(productId: string): void {
    this.confirmDialog.confirm({
      title: 'Delete Product',
      message: 'Are you sure you want to delete this product?',
      confirmText: 'Yes, delete',
      cancelText: 'Cancel'
    }).subscribe(confirmed => {
      if (!confirmed) return;

      this.productService.deleteProduct(productId).subscribe({
        next: (success) => {
          if (success) {
            this.alertService.showSuccess('Product deleted successfully');
            this.loadProducts(this.pageIndex());
          } else {
            this.alertService.showError('Failed to delete product');
          }
        },
        error: () => {
          this.alertService.showError('Product not found');
        }
      });
    });
  }

  logOut(): void {
    this.authService.logout();
  }
}