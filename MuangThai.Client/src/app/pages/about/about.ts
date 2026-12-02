import { Component, inject, OnInit, signal } from '@angular/core';
import { ApiService } from '../../core/api.service';

interface AboutItem { RowID: number; AboutDetail: string; }

@Component({
  selector: 'app-about',
  template: `
    <h2>เกี่ยวกับเรา</h2>
    @for (item of items(); track item.RowID) {
      <section [innerHTML]="item.AboutDetail"></section>
    } @empty {
      <p>ไม่มีข้อมูล</p>
    }
  `,
})
export class About implements OnInit {
  private readonly api = inject(ApiService);
  readonly items = signal<AboutItem[]>([]);

  async ngOnInit() {
    this.items.set(await this.api.get<AboutItem[]>('/Home/About_GetData'));
  }
}
