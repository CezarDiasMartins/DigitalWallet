import { Component, computed, input, output } from '@angular/core';

@Component({
  standalone: true,
  selector: 'app-pagination',
  templateUrl: './pagination.component.html',
  styleUrl: './pagination.component.scss',
})
export class PaginationComponent {
  readonly totalItems = input.required<number>();
  readonly pageSize = input(10);
  readonly page = input(1);
  readonly showRange = input(false);
  protected readonly end = computed(() =>
    Math.min(this.currentPage() * this.pageSize(), this.totalItems()),
  );
  readonly pageChange = output<number>();

  protected readonly totalPages = computed(() => {
    const size = Math.trunc(this.pageSize());
    return size > 0 ? Math.ceil(this.totalItems() / size) : 0;
  });

  protected readonly currentPage = computed(() =>
    Math.max(1, Math.min(Math.trunc(this.page()) || 1, this.totalPages())),
  );

  protected readonly pages = computed(() => {
    const last = this.totalPages();
    const current = this.currentPage();

    if (last <= 7)
      return Array.from({ length: last }, (_, index) => index + 1);
    if (current <= 4)
      return [1, 2, 3, 4, 5, 'next', last];
    if (current >= last - 3)
      return [1, 'previous', last - 4, last - 3, last - 2, last - 1, last];
    return [1, 'previous', current - 1, current, current + 1, 'next', last];
  });

  protected goTo(page: number): void {
    if (page >= 1 && page <= this.totalPages() && page !== this.currentPage())
      this.pageChange.emit(page);
  }
}