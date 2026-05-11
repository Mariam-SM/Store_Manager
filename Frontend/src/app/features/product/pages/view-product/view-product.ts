import { CurrencyPipe, DatePipe } from '@angular/common';
import { ChangeDetectionStrategy, Component, OnInit, signal } from '@angular/core';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { AlertService } from '../../../../core/services/alert-service';
import { ConfirmDialogService } from '../../../../core/services/confirm-dialog-service';
import { Product } from '../../core/models/product.model';
import { ProductStatus } from '../../core/models/product-status.enum';
import { ProductService } from '../../core/services/product-service';
import { ProductStatusPipe } from '../../core/pipes/product-status.pipe';
import { ProductStatusHistoryResponse } from '../../../product-status-history/core/models/product-status-history-response';
import { ProductStatusHistoryService } from '../../../product-status-history/core/services/product-status-history.service';
import { AuthService } from '../../../auth/core/services/auth.service';
import { HasClaimDirective } from '../../../../shared/components/directives/has-claim-directive';

@Component({
  selector: 'app-view-product',
  standalone: true,
  imports: [CurrencyPipe, DatePipe, ProductStatusPipe, FormsModule,HasClaimDirective],
  templateUrl: './view-product.html',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class ViewProductComponent implements OnInit {

  product       = signal<Product | null>(null);
  statusHistory = signal<ProductStatusHistoryResponse[]>([]);
  loading       = signal(false);

  private productId = '';

  statuses = Object.keys(ProductStatus)
    .filter(key => isNaN(Number(key)))
    .map(key => ({
      label: key.replace(/([A-Z])/g, ' $1').trim(),
      value: ProductStatus[key as keyof typeof ProductStatus] as number
    }));


  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private productService: ProductService,
    private historyService: ProductStatusHistoryService,
    private alertService: AlertService,
    private authService: AuthService,
    private confirmDialog: ConfirmDialogService
  ) {}

  ngOnInit(): void {
    this.productId = this.route.snapshot.paramMap.get('id') ?? '';
    this.loadProduct();
    this.loadHistory();
  }

  loadProduct(): void {
    this.loading.set(true);
    this.productService.getProductById(this.productId).subscribe({
      next: (res) => {
        this.product.set(res);
        this.loading.set(false);
      },
      error: () => this.loading.set(false)
    });
  }

  loadHistory(): void {
  this.historyService.getProductStatusHistories({
    productId: this.productId,
    pageIndex: 1,
    pageSize: 10
  }).subscribe({
    next: (res) => this.statusHistory.set(res.items)
  });
}

  onChangeStatus(product: Product, newStatus: number): void {

    const currentStatus = product.status;

  
    if (newStatus === currentStatus) {
      this.alertService.showError('Same status selected');
      return;
    }


    this.product.set({ ...product, status: currentStatus });

    this.confirmDialog.confirm({
      title: 'Change Product Status',
      message: 'Are you sure you want to change the product status?',
      confirmText: 'Yes, change',
      cancelText: 'Cancel'
    }).subscribe(confirmed => {

      if (!confirmed) return;

      this.productService.changeProductStatus(this.productId, newStatus).subscribe({
        next: () => {
          this.alertService.showSuccess('Product status changed successfully');

          this.product.set({ ...product, status: newStatus });

          this.loadHistory();
        },
        error: () => {
          this.alertService.showError('Failed to change product status');
        }
      });

    });
  }

  
  // canDelete(): boolean {
  // return this.authService.hasClaim('products:delete');
  // }

  onDelete(): void {
    this.confirmDialog.confirm({
      title: 'Delete Product',
      message: 'Are you sure you want to delete this product?',
      confirmText: 'Yes, delete',
      cancelText: 'Cancel'
    }).subscribe(confirmed => {
      if (!confirmed) return;

      this.productService.deleteProduct(this.productId).subscribe({
        next: (success) => {
          if (success) {
            this.alertService.showSuccess('Product deleted successfully');
            this.router.navigate(['/products']);
          } else {
            this.alertService.showError('Failed to delete product, please try again');
          }
        },
        error: () => {
          this.alertService.showError('Product not found or already deleted');
        }
      });
    });
  }


  
  goBack(): void {
    this.router.navigate(['/products']);
  }
}