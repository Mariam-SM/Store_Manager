import { NgClass } from '@angular/common';
import { ChangeDetectionStrategy, Component, computed, input, output } from '@angular/core';

@Component({
  selector: 'app-pagination',
  standalone: true,
  imports: [NgClass],
  templateUrl: './pagination-component.html',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class PaginationComponent {

  totalCount  = input.required<number>();
  pageSize    = input<number>(10);
  currentPage = input<number>(1);

  pageChange = output<number>();

  totalPages = computed(() =>
    Math.ceil(this.totalCount() / this.pageSize())
  );

  pages = computed(() =>
    Array.from({ length: this.totalPages() }, (_, i) => i + 1)
  );

  goTo(page: number) {
    if (page < 1 || page > this.totalPages() || page === this.currentPage()) return;
    this.pageChange.emit(page);
  }
}