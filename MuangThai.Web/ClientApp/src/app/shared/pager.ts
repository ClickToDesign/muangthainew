import { ChangeDetectionStrategy, Component, computed, input, output } from '@angular/core';

/** ตัวแบ่งหน้าแบบเดียวกับ uib-pagination เดิม: << หน้าแรก | < ย้อนกลับ | 1 2 3 | ถัดไป > | หน้าสุดท้าย >> */
@Component({
  selector: 'app-pager',
  changeDetection: ChangeDetectionStrategy.Default,
  template: `
    <ul class="pagination pagination-sm">
      <li [class.disabled]="page() <= 1"><a href="#" (click)="go($event, 1)">&lt;&lt; หน้าแรก</a></li>
      <li [class.disabled]="page() <= 1"><a href="#" (click)="go($event, page() - 1)">&lt; ย้อนกลับ</a></li>
      @for (n of numbers(); track n) {
        <li [class.active]="n === page()"><a href="#" (click)="go($event, n)">{{ n }}</a></li>
      }
      <li [class.disabled]="page() >= pages()"><a href="#" (click)="go($event, page() + 1)">ถัดไป &gt;</a></li>
      <li [class.disabled]="page() >= pages()"><a href="#" (click)="go($event, pages())">หน้าสุดท้าย &gt;&gt;</a></li>
    </ul>
  `,
})
export class Pager {
  readonly page = input.required<number>();
  readonly pageSize = input(10);
  readonly total = input(0);
  readonly maxSize = input(10);
  readonly pageChange = output<number>();
  readonly pages = computed(() => Math.max(1, Math.ceil(this.total() / this.pageSize())));
  readonly numbers = computed(() => {
    const max = this.maxSize(), pages = this.pages();
    let start = Math.max(1, this.page() - Math.floor(max / 2));
    const end = Math.min(pages, start + max - 1);
    start = Math.max(1, end - max + 1);
    return Array.from({ length: end - start + 1 }, (_, i) => start + i);
  });
  go(e: Event, p: number) { e.preventDefault(); if (p >= 1 && p <= this.pages() && p !== this.page()) this.pageChange.emit(p); }
}
