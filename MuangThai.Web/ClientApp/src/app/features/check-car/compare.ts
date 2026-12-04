import { DecimalPipe } from '@angular/common';
import { ChangeDetectionStrategy, Component, computed, inject, input, OnInit, signal } from '@angular/core';
import { Router } from '@angular/router';
import { ApiResult, ApiService } from '../../core/api.service';
import { AuthService } from '../../core/auth.service';
import { DialogService } from '../../core/dialog.service';
import { SessionService } from '../../core/session.service';
import { applySearchParam, CheckPremForm } from './car-form';
import { SearchItem } from './search';

/** หน้าเปรียบเทียบแบบประกัน: /compare/:search/:key  หรือ /compare/:search/:key/:quotationNo (เปิดจากข้อเสนอที่บันทึกไว้) */
@Component({
  selector: 'app-compare',
  changeDetection: ChangeDetectionStrategy.Default,
  imports: [DecimalPipe],
  template: `
    <div class="page-carcompare">
      <div><small class="pull-right">{{ auth.me().Version }}</small></div>
      <button type="button" (click)="back()" class="back-btn btn btn-info"><h5><i class="fa fa-reply"></i> ย้อนกลับ&nbsp;&nbsp;</h5></button>
      @if (!quotationNo() && items().length) {
        <button type="button" (click)="createQuotation()" [disabled]="creating()" class="quotation-btn btn btn-danger"><h5>{{ creating() ? 'กำลังสร้างใบเสนอราคา' : 'บันทึก / พิมพ์ใบเสนอราคา' }}&nbsp;&nbsp;</h5></button>
      }
      @if (quotationNo()) {
        <a class="quotation-btn btn btn-danger" [href]="'/report-viewer/quotation/' + quotationNo()" target="_blank" rel="noopener"><h5><i class="glyphicon glyphicon-print"></i> ดู / พิมพ์ใบเสนอราคา&nbsp;&nbsp;</h5></a>
      }
      <p></p>
      <div class="row">
        <div class="col-sm-1">&nbsp;</div>
        <div class="col-sm-11">
          @if (jobType() === '1') { <h3><strong>งานประกันภัยรถยนต์สำหรับลูกค้าทั่วไป</strong></h3> }
          @if (jobType() === '2') { <h3><strong>งานประกันภัยรถยนต์สำหรับลูกค้าโอนเล่มสินเชื่อเงินให้ใจ</strong></h3> }
          <h3>
            @if (loading()) { <span class="text-danger"><i class="glyphicon glyphicon-refresh spinning"></i> กำลังแสดง</span> }
            ข้อมูลเปรียบเทียบสำหรับ <strong class="text-green">{{ car().b }} {{ car().m }}</strong> ปี&nbsp;{{ car().y }}
            @if (!loading() && items().length > 0) { <span>({{ rateGroup() }})</span> }
          </h3>
        </div>
      </div>
      <div class="table-responsive">
        <table class="table table-striped"><tbody>
          <tr><td style="width:400px"><strong>ประเภทกรมธรรม์ :</strong></td>
            @for (i of items(); track i.PackageKey) { <td style="width:350px"><h4 class="bg-primary text-center"><strong>{{ i.CampaignCode }}</strong></h4><h4 class="text-green"><strong>{{ i.PolTypeName }}</strong></h4></td> }</tr>
          <tr><td style="width:300px"><strong>เบี้ยประกันภัย :</strong></td>
            @for (i of items(); track i.PackageKey) { <td style="width:350px"><h3><strong class="text-yellow">{{ i.PremStm }}</strong> บาท</h3></td> }</tr>
          <tr><td class="modal-header" [attr.colspan]="items().length + 1">ความคุ้มครองรถยนต์เอาประกัน</td></tr>
          <tr><td><strong>ประเภทการซ่อม :</strong></td>@for (i of items(); track i.PackageKey) { <td>{{ i.RenovType }}</td> }</tr>
          <tr><td><strong>ทุนประกันภัย :</strong></td>@for (i of items(); track i.PackageKey) { <td>{{ quotationNo() ? i.SumInsure : (i.SumInsure | number) }}</td> }</tr>
          <tr><td><strong>สูญหายไฟไหม้ :</strong></td>@for (i of items(); track i.PackageKey) { <td>{{ i.FTSI }}</td> }</tr>
          <tr><td><strong>เสียหายต่อชีวิต/คน :</strong></td>@for (i of items(); track i.PackageKey) { <td>{{ i.TPBI_PerPerson }}</td> }</tr>
          <tr><td><strong>เสียหายต่อชีวิต/ครั้ง :</strong></td>@for (i of items(); track i.PackageKey) { <td>{{ i.TPBI_PerTime }}</td> }</tr>
          <tr><td><strong>ความเสียหายต่อทรัพย์สิน :</strong></td>@for (i of items(); track i.PackageKey) { <td>{{ i.TPPD }}</td> }</tr>
          <tr><td><strong>ความเสียหายส่วนแรก :</strong></td>@for (i of items(); track i.PackageKey) { <td>{{ i.Deduct_Schuldig }}</td> }</tr>
          @if (showSpecial()) {
            <tr class="text-green"><td><strong>โจรกรรมทรัพย์สินส่วนบุคคล / ปี :</strong></td>@for (i of items(); track i.PackageKey) { <td>{{ i.Burglary | number }}</td> }</tr>
            <tr class="text-green"><td><strong>เงินชดเชยปลอบขวัญ / ครั้ง :</strong></td>@for (i of items(); track i.PackageKey) { <td>{{ i.CampaignCode === '2PCARE' ? '1,000' : '' }}</td> }</tr>
          }
          <tr><td></td>@for (i of items(); track i.PackageKey) {
            <td><button type="button" (click)="buy(i)" class="btn btn-primary" style="margin-top:10px"><i class="fa fa-shopping-cart"></i> สร้างใบคำขอเพื่อชำระเงิน!</button></td> }</tr>
        </tbody></table>
      </div>
    </div>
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
  protected readonly auth = inject(AuthService);
  readonly jobType = signal('1');
  readonly car = signal({ b: '', m: '', y: '' });
  readonly showSpecial = computed(() => this.items().some(i => i.Burglary > 0 || i.CampaignCode === '2PCARE'));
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
    this.jobType.set(d['JobType'] || '1');
    this.car.set({ b: d['CarBrandName'], m: d['CarModelName'], y: d['CarYear'] });
    this.items.set(res.Data);
    this.rateGroup.set(res.RateGroupName ?? '');
  }

  private async loadSearch() {
    const form = await this.api.get<CheckPremForm>('/Data/GetCheckPremData');
    applySearchParam(decodeURIComponent(this.search() ?? ''), form);
    this.filter = form;
    this.jobType.set(form.JobType || '1');
    this.car.set({ b: (form as any).CarBrandName, m: (form as any).CarModelName, y: (form as any).CarYear });
    const res = await this.api.post<ApiResult & { Data?: SearchItem[]; RateGroupName?: string }>('/CheckCar/Search_GetData', { model: form });
    if (!this.session.check(res)) return;
    const wanted = (this.key() ?? '').split(',').filter(Boolean);
    this.items.set(wanted.map(k => res.Data?.find(x => x.PackageKey === k)).filter((x): x is SearchItem => !!x));
    this.rateGroup.set(res.RateGroupName ?? '');
  }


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
        const url = '/report-viewer/quotation/' + encodeURIComponent(res.QuotationNo);
        if (win) win.location.href = url; else window.open(url, '_blank');
        await this.dialog.success('สร้างใบเสนอราคาเลขที่ ' + res.QuotationNo + ' เรียบร้อยแล้ว');
      } else { win?.close(); await this.dialog.error(res.Message ?? 'สร้างใบเสนอราคาไม่สำเร็จ'); }
    } catch (e) { win?.close(); throw e; }
    finally { this.creating.set(false); }
  }

  back() { history.back(); }
}
