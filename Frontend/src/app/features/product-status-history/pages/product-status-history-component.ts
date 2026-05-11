import { ChangeDetectionStrategy, Component, OnInit, inject, signal } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule } from '@angular/forms';
import { DatePipe } from '@angular/common';
import { ProductStatus } from '../../product/core/models/product-status.enum';

import { ProductStatusPipe } from '../../product/core/pipes/product-status.pipe';
import { ProductStatusHistoryFilter } from '../core/models/product-status-history-filter';
import { ProductStatusHistoryResponse } from '../core/models/product-status-history-response';
import { ProductStatusHistoryService } from '../core/services/product-status-history.service';
import { AlertService } from '../../../core/services/alert-service';
import { PaginationComponent } from '../../../shared/components/pagination/pagination-component';


@Component({
  selector: 'app-product-status-history',
  standalone: true,
  imports: [ReactiveFormsModule, DatePipe, ProductStatusPipe, PaginationComponent],
  templateUrl: './product-status-history-component.html',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class ProductStatusHistoryComponent implements OnInit {

  private historyService = inject(ProductStatusHistoryService);
  private alertService   = inject(AlertService);
  private fb             = inject(FormBuilder);

  histories  = signal<ProductStatusHistoryResponse[]>([]);
  totalCount = signal<number>(0);
  pageIndex  = signal<number>(1);
  loading    = signal(false);

  filterForm!: FormGroup;

  statuses = [
    { label: 'All', value: null },
    ...Object.entries(ProductStatus)
        .filter(([, value]) => typeof value === 'number')
        .map(([key, value]) => ({
        label: key.replace(/([A-Z])/g, ' $1').trim(),
        value: value as number
        }))
    ];

  ngOnInit(): void {
    this.filterForm = this.fb.group({
      productName: [''],
      oldStatus:   [null],
      newStatus:   [null],
      fromDate:    [''],
      toDate:      [''],
    });

    this.loadHistories();
  }

  loadHistories(pageIndex: number = 1): void {
    this.loading.set(true);
    this.pageIndex.set(pageIndex);

    const raw = this.filterForm.value;

    const filter: ProductStatusHistoryFilter = {
      pageIndex: this.pageIndex(),
      pageSize:  10,
    };

    if (raw.productName)          filter.productName = raw.productName;
    if (raw.oldStatus != null)    filter.oldStatus   = raw.oldStatus;
    if (raw.newStatus != null)    filter.newStatus   = raw.newStatus;
    if (raw.fromDate)             filter.fromDate    = raw.fromDate;
    if (raw.toDate)               filter.toDate      = raw.toDate;

    this.historyService.getProductStatusHistories(filter).subscribe({
      next: (result) => {
        this.histories.set(result.items);
        this.totalCount.set(result.totalCount);
        this.loading.set(false);
      },
      error: () => {
        this.alertService.showError('Failed to load status history.');
        this.loading.set(false);
      }
    });
  }

  onSearch(): void {
    this.loadHistories(1);
  }

  onReset(): void {
    this.filterForm.reset({
      productName: '',
      oldStatus:   null,
      newStatus:   null,
      fromDate:    '',
      toDate:      '',
    });
    this.loadHistories(1);
  }
}