import { DecimalPipe, JsonPipe } from '@angular/common';
import { Component, effect, inject, input, OnInit, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { ApiResult, ApiService } from '../../core/api.service';
import { DialogService } from '../../core/dialog.service';
import { SessionService } from '../../core/session.service';
import { buildSearchParam, CarFormService } from './car-form';
import { CarFormFields } from './car-form-fields';

export interface SearchItem {
  No: number; IsCompare: boolean; CampaignCode: string; PolTypeName: string; PremStm: string; RenovType: string; SumInsure: number;
  FTSI: string; TPBI_PerPerson: string; TPBI_PerTime: string; TPPD: string; Deduct_Schuldig: string; Burglary: number;
  PackageKey: string; BuyKey: string;
}

@Component({
  selector: 'app-search',
  imports: [FormsModule, CarFormFields, DecimalPipe, JsonPipe],
  providers: [CarFormService],
  template: `
    <h2>ผลการค้นหาเบี้ยประกันภัย</h2>
    <details>
      <summary>แก้ไขข้อมูลการค้นหา</summary>
      <form (ngSubmit)="search()"><app-car-form-fields [showSumInsure]="true" /><button type="submit" class="blue-black">ค้นหา</button></form>
    </details>

    @if (rateGroup()) { <p>กลุ่มรถ: {{ rateGroup() }}</p> }
    @if (loading()) { <p>กำลังค้นหา ...</p> }

    <div class="cards">
      @for (item of items(); track item.PackageKey) {
        <article class="card">
          <header><small>{{ item.CampaignCode }}</small><h3>{{ item.PolTypeName }}</h3><strong>{{ item.PremStm }}</strong> บาท</header>
          <table class="grid">
            <tr><th>ซ่อม</th><td>{{ item.RenovType }}</td></tr>
            <tr><th>ทุนประกัน</th><td>{{ item.SumInsure | number: '1.0-0' }}</td></tr>
            <tr><th>สูญหาย/ไฟไหม้</th><td>{{ item.FTSI }}</td></tr>
            <tr><th>บุคคลภายนอก/คน</th><td>{{ item.TPBI_PerPerson }}</td></tr>
            <tr><th>บุคคลภายนอก/ครั้ง</th><td>{{ item.TPBI_PerTime }}</td></tr>
            <tr><th>ทรัพย์สิน</th><td>{{ item.TPPD }}</td></tr>
            <tr><th>ส่วนแรก</th><td>{{ item.Deduct_Schuldig }}</td></tr>
            @if (item.Burglary > 0) { <tr><th>โจรกรรมทรัพย์สิน</th><td>{{ item.Burglary | number }}</td></tr> }
          </table>
          <div class="actions">
            <button type="button" (click)="detail(item)">รายละเอียด</button>
            @if (cf.form()?.JobType === '1') {
              <label><input type="checkbox" [name]="'cmp' + item.PackageKey" [(ngModel)]="item.IsCompare" /> เปรียบเทียบ</label>
            }
            <button type="button" (click)="buy(item)">ซื้อ</button>
          </div>
        </article>
      } @empty {
        @if (!loading()) { <p>ไม่พบแบบประกันภัย</p> }
      }
    </div>
    @if (cf.form()?.JobType === '1' && items().length) { <button type="button" (click)="compare()">เปรียบเทียบแบบประกัน</button> }

    @if (detailRows(); as rows) {
      <dialog open class="modal">
        <h3>รายละเอียดความคุ้มครอง</h3>
        <pre>{{ rows | json }}</pre>
        <button type="button" (click)="detailRows.set(null)">ปิด</button>
      </dialog>
    }
  `,
})
export class Search implements OnInit {
  protected readonly cf = inject(CarFormService);
  private readonly api = inject(ApiService);
  private readonly dialog = inject(DialogService);
  private readonly session = inject(SessionService);
  private readonly router = inject(Router);

  /** จาก route /search/:key */
  readonly key = input<string>();
  readonly items = signal<SearchItem[]>([]);
  readonly rateGroup = signal('');
  readonly loading = signal(false);
  readonly detailRows = signal<unknown[] | null>(null);
  private reqId = 0;

  async ngOnInit() {
    await this.cf.init(this.key() ? decodeURIComponent(this.key()!) : undefined);
    await this.search();
  }

  async search() {
    const f = this.cf.form();
    if (!f || !this.cf.isReadyForSearch()) return;
    const id = ++this.reqId;
    this.loading.set(true);
    this.items.set([]);
    try {
      const res = await this.api.post<ApiResult & { Data?: SearchItem[]; RateGroupName?: string }>('/CheckCar/Search_GetData', { model: f });
      if (id !== this.reqId || !this.session.check(res)) return;
      let row = 1, count = 1;
      const data = (res.Data ?? []).map(i => {
        const x = { ...i, No: row, IsCompare: false };
        if (count === 3) { count = 1; row++; } else count++;
        return x;
      });
      this.items.set(data);
      this.rateGroup.set(res.RateGroupName ?? '');
    } catch { await this.dialog.error('ค้นหาไม่สำเร็จ'); }
    finally { if (id === this.reqId) this.loading.set(false); }
  }

  async detail(item: SearchItem) {
    const rows = await this.api.get<unknown[]>('/CheckCar/Search_GetDetail', { packid: item.PackageKey });
    this.detailRows.set(rows);
  }

  compare() {
    const f = this.cf.form();
    const picked = this.items().filter(i => i.IsCompare).map(i => i.PackageKey);
    if (!f) return;
    if (!picked.length) return void this.dialog.warning('คุณยังไม่ได้เลือกรายการที่จะเปรียบเทียบ');
    void this.router.navigate(['/compare', buildSearchParam(f), picked.join(',')]);
  }

  buy(item: SearchItem) {
    const f = this.cf.form();
    if (!f) return;
    void this.router.navigate(['/buy-insure', f.JobType, f.CarBrand, f.CarModel, f.CarYear, f.EngineSize, item.BuyKey]);
  }
}
