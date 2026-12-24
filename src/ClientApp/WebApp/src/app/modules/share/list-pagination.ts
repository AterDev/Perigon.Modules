import { computed, signal, type Signal } from '@angular/core';
import type { PageEvent } from '@angular/material/paginator';

export class ListPagination {
  readonly total = signal(0);
  pageIndex = 0;
  pageSize = 20;

  private readonly reload: () => void;

  constructor(reload: () => void) {
    this.reload = reload;
  }

  get params() {
    return { pageIndex: this.pageIndex + 1, pageSize: this.pageSize };
  }

  change(event: PageEvent): void {
    this.pageIndex = event.pageIndex;
    this.pageSize = event.pageSize;
    this.reload();
  }

  search(): void {
    this.pageIndex = 0;
    this.reload();
  }

  // 删除或审核后，当前页可能已经不存在。
  accept(count: number): boolean {
    this.total.set(count);
    const lastPage = Math.max(0, Math.ceil(count / this.pageSize) - 1);
    if (this.pageIndex <= lastPage) return true;
    this.pageIndex = lastPage;
    this.reload();
    return false;
  }
}

// 用于一次返回完整集合的接口，保留原始集合供选择器和树结构使用。
export function localPagination<T>(source: Signal<T[]>) {
  const index = signal(0);
  const pageSize = signal(20);
  const pageIndex = computed(() =>
    Math.min(index(), Math.max(0, Math.ceil(source().length / pageSize()) - 1)),
  );
  const items = computed(() => {
    const start = pageIndex() * pageSize();
    return source().slice(start, start + pageSize());
  });

  return {
    items,
    pageIndex,
    pageSize,
    reset: () => index.set(0),
    change(event: PageEvent) {
      index.set(event.pageIndex);
      pageSize.set(event.pageSize);
    },
  };
}
