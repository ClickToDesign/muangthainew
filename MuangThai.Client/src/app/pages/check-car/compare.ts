import { DecimalPipe, JsonPipe } from '@angular/common';
import { Component, inject, input, OnInit, signal } from '@angular/core';
import { Router } from '@angular/router';
import { ApiResult, ApiService } from '../../core/api.service';
import { DialogService } from '../../core/dialog.service';
import { SessionService } from '../../core/session.service';
import { applySearchParam, CheckPremForm } from './car-form';
import { SearchItem } from './search';

/** หน้าเปรียบเทียบแบบประกัน: /compare/:search/:key  หรือ /compare/:search/:key/:quotationNo (เปิดจากข้อเสนอที่บันทึกไว้) */
@Component({
  selector: 'app-compare',
  imports: [DecimalPipe, JsonPipe],
  template: `
    <h2>เปรียบเทียบแบบประกันภัย</h2>
    @if (loading()) { <p>กำลังโหลด ...</p> }
    @if (rateGroup()) { <p>กลุ่มรถ: {{ rateGroup() }}</p> }
    <div class="scroll-x">
      <table class="grid compare">
        <thead><tr><th></th>@for (i of items(); track i.PackageKey) { <th>{{ i.PolTypeName }}<br /><small>{{ i.CampaignCode }}</small></th> }</tr></thead>
        <tbody>
          <tr><th>เบี้ยประกัน (บาท)</th>@for (i of items(); track i.PackageKey) { <td class="num"><strong>{{ i.PremStm }}</strong></td> }</tr>
          <tr><th>ซ่อม</th>@for (i of items(); track i.PackageKey) { <td>{{ i.RenovType }}</td> }</tr>
          <tr><th>ทุนประกัน</th>@for (i of items(); track i.PackageKey) { <td class="num">{{ i.SumInsure | number: '1.0-0' }}</td> }</tr>
          <tr><th>สูญหาย/ไฟไหม้</th>@for (i of items(); track i.PackageKey) { <td class="num">{{ i.FTSI }}</td> }</tr>
          <tr><th>บุคคลภายนอก/คน</th>@for (i of items(); track i.PackageKey) { <td class="num">{{ i.TPBI_PerPerson }}</td> }</tr>
          <tr><th>บุคคลภายนอก/ครั้ง</th>@for (i of items(); track i.PackageKey) { <td class="num">{{ i.TPBI_PerTime }}</td> }</tr>
          <tr><th>ทรัพย์สิน</th>@for (i of items(); track i.PackageKey) { <td class="num">{{ i.TPPD }}</td> }</tr>
          <tr><th>ส่วนแรก</th>@for (i of items(); track i.PackageKey) { <td class="num">{{ i.Deduct_Schuldig }}</td> }</tr>
          <tr><th></th>@for (i of items(); track i.PackageKey) {
            <td class="actions"><button type="button" (click)="detail(i)">รายละเอียด</button><button type="button" (click)="buy(i)">ซื้อ</button></td> }</tr>
        </tbody>
      </table>
    </div>
    <div class="actions">
      <button type="button" (click)="back()">กลับ</button>
      @if (!quotationNo() && items().length) { <button type="button" (click)="createQuotation()" [disabled]="creating()">{{ creating() ? 'กำลังสร้างใบเสนอราคา' : 'สร้างใบเสนอราคา (PDF)' }}</button> }
      @if (quotationNo()) { <a class="btn" [href]="'/Member/Quotation_Pdf?no=' + quotationNo()" target="_blank" rel="noopener">พิมพ์ใบเสนอราคา (PDF)</a> }
    </div>
    @if (detailRows(); as rows) {
      <dialog open class="modal"><h3>รายละเอียดความคุ้มครอง</h3><pre>{{ rows | json }}</pre><button type="button" (click)="detailRows.set(null)">ปิด</button></dialog>
    }
  `,
})
export class Compare implements OnInit {
  private readonly api = inject(ApiService);
  private readonly dialog = inject(DialogService);
  private readonly session = inject(SessionService);
  private readonly router = inject(Router);

  readonly search = input<string>();
  readonly key = input<string>();
  readonly quotationNo = input<string>();
  readonly items = signal<SearchItem[]>([]);
  readonly rateGroup = signal('');
  readonly loading = signal(true);
  readonly creating = signal(false);
  readonly detailRows = signal<unknown[] | null>(null);
  private filter: Partial<CheckPremForm> = {};

  async ngOnInit() {
    try {
      const q = this.quotationNo();
      if (q) await this.loadQuotation(q); else await this.loadSearch();
    } catch { await this.dialog.error('โหลดข้อมูลไม่สำเร็จ'); }
    finally { this.loading.set(false); }
  }

  private async loadQuotation(no: string) {
    const res = await this.api.get<ApiResult & { Data?: (SearchItem & Record<string, string>)[]; RateGroupName?: string }>('/CheckCar/Compare_GetQuotation', { id: no });
    if (!this.session.check(res) || !res.Data?.length) return;
    const d = res.Data[0];
    this.filter = { CarBrand: d['CarBrand'], CarBrandName: d['CarBrandName'], CarModel: d['CarModel'], CarModelName: d['CarModelName'], CarYear: d['CarYear'], EngineSize: d['EngineSize'], JobType: d['JobType'] };
    this.items.set(res.Data);
    this.rateGroup.set(res.RateGroupName ?? '');
  }

  private async loadSearch() {
    const form = await this.api.get<CheckPremForm>('/Data/GetCheckPremData');
    applySearchParam(decodeURIComponent(this.search() ?? ''), form);
    this.filter = form;
    const res = await this.api.post<ApiResult & { Data?: SearchItem[]; RateGroupName?: string }>('/CheckCar/Search_GetData', { model: form });
    if (!this.session.check(res)) return;
    const wanted = (this.key() ?? '').split(',').filter(Boolean);
    this.items.set(wanted.map(k => res.Data?.find(x => x.PackageKey === k)).filter((x): x is SearchItem => !!x));
    this.rateGroup.set(res.RateGroupName ?? '');
  }

  async detail(i: SearchItem) { this.detailRows.set(await this.api.get<unknown[]>('/CheckCar/Search_GetDetail', { packid: i.PackageKey })); }

  buy(i: SearchItem) {
    const f = this.filter;
    const base = ['/buy-insure', f.JobType ?? '', f.CarBrand ?? '', f.CarModel ?? '', f.CarYear ?? '', f.EngineSize ?? '', i.BuyKey];
    void this.router.navigate(this.quotationNo() ? [...base, this.quotationNo()!] : base);
  }

  /** สร้างใบเสนอราคาจากแบบที่เลือก (แทน Reports/Quotation.aspx เดิม) แล้วเปิด PDF */
  async createQuotation() {
    const f = this.filter as Record<string, string>;
    this.creating.set(true);
    const win = window.open('', '_blank');   // เปิดแท็บในจังหวะคลิกทันที (ไม่ถูกบล็อกเหมือนเปิดหลัง await) แล้วค่อยพาไปยัง PDF
    try {
      const res = await this.api.post<ApiResult & { QuotationNo?: string }>('/CheckCar/Quotation_Create', {
        coverage: this.items().map(i => i.BuyKey).join(','), carBrand: f['CarBrand'], carBrandName: f['CarBrandName'], carModel: f['CarModel'],
        carModelName: f['CarModelName'], carYear: f['CarYear'], engineSize: f['EngineSize'], carProv: f['CarProv'], doorSize: f['DoorSize'],
        transmission: f['Transmission'], fuelType: f['FuelType'],
      });
      if (!this.session.check(res)) { win?.close(); return; }
      if (res.Action && res.QuotationNo) {
        const url = '/Member/Quotation_Pdf?no=' + encodeURIComponent(res.QuotationNo);
        if (win) win.location.href = url; else window.open(url, '_blank');
        await this.dialog.success('สร้างใบเสนอราคาเลขที่ ' + res.QuotationNo + ' เรียบร้อยแล้ว');
      } else { win?.close(); await this.dialog.error(res.Message ?? 'สร้างใบเสนอราคาไม่สำเร็จ'); }
    } catch (e) { win?.close(); throw e; }
    finally { this.creating.set(false); }
  }

  back() { history.back(); }
}
