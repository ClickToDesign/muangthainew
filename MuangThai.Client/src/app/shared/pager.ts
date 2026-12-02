import { Component, input, output, computed } from '@angular/core';

@Component({
  selector: 'app-pager',
  template: `
    <nav class="pager">
      <button type="button" (click)="go(page() - 1)" [disabled]="page() <= 1">ก่อนหน้า</button>
      <span>หน้า {{ page() }} / {{ pages() }} (ทั้งหมด {{ total() }} รายการ)</span>
      <button type="button" (click)="go(page() + 1)" [disabled]="page() >= pages()">ถัดไป</button>
    </nav>
  `,
})
export class Pager {
  readonly page = input.required<number>();
  readonly pageSize = input(10);
  readonly total = input(0);
  readonly pageChange = output<number>();
  readonly pages = computed(() => Math.max(1, Math.ceil(this.total() / this.pageSize())));
  go(p: number) { if (p >= 1 && p <= this.pages()) this.pageChange.emit(p); }
}
