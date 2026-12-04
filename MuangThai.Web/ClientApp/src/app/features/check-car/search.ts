import { DecimalPipe, NgClass } from '@angular/common';
import { ChangeDetectionStrategy, Component, computed, inject, input, OnInit, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { ApiResult, ApiService } from '../../core/api.service';
import { AuthService } from '../../core/auth.service';
import { FilterService } from '../../core/legacy';
import { DialogService } from '../../core/dialog.service';
import { SessionService } from '../../core/session.service';
import { BRAND_SHORTCUTS, buildSearchParam, CarFormService } from './car-form';
import { CarFormFields } from './car-form-fields';

export interface SearchItem {
  No: number; IsCompare: boolean; CampaignCode: string; PolTypeName: string; PremStm: string; RenovType: string; SumInsure: number;
  FTSI: string; TPBI_PerPerson: string; TPBI_PerTime: string; TPPD: string; Deduct_Schuldig: string; Burglary: number;
  PackageKey: string; BuyKey: string;
}

@Component({
  selector: 'app-search',
  changeDetection: ChangeDetectionStrategy.Default,
  imports: [FormsModule, CarFormFields, DecimalPipe, NgClass],
  providers: [CarFormService],
  template: `
    <div class="page-checkcar">
      <section class="our_advisor_inner_sec">
        <div class="container">
          <div><small class="pull-right">{{ auth.me().Version }}</small></div>
          <div class="row">
            <div class="col-sm-6">
              @if (cf.form()?.JobType === '1') { <h3><strong>งานประกันภัยรถยนต์สำหรับลูกค้าทั่วไป</strong></h3> }
              @if (cf.form()?.JobType === '2') { <h3><strong>งานประกันภัยรถยนต์สำหรับลูกค้าโอนเล่มสินเชื่อเงินให้ใจ</strong></h3> }
              <h3>
                @if (loading()) { <span class="text-danger"><i class="glyphicon glyphicon-refresh spinning"></i> กำลังค้นหา</span> }
                @else { <span>พบ <strong class="text-blue">{{ items().length }}</strong></span> }
                ข้อเสนอสำหรับ <strong class="text-green">{{ cf.form()?.CarBrandName }} {{ cf.form()?.CarModelName }}</strong> ปี&nbsp;{{ cf.form()?.CarYear }} <br />
                @if (!loading() && items().length > 0) { <span>({{ rateGroup() }})</span> }
              </h3>
            </div>
            <div class="col-sm-6">
              <p></p>
              <form class="form-horizontal">
                <div class="form-group form-sm">
                  <label class="col-sm-5 control-label"><strong class="text-blue">ทุนประกัน</strong></label>
                  <div class="col-sm-7">
                    <select name="sumInsure" class="form-control" [ngModel]="cf.form()?.SumInsure ?? ''" (ngModelChange)="setSumInsure($event)">
                      <option value="">--- ไม่ระบุ ---</option>
                      @for (v of sumInsureOptions(); track v) { <option [value]="v">{{ v | number: '1.0-0' }}</option> }
                    </select>
                  </div>
                </div>
              </form>
            </div>
          </div>
        </div>
      </section>

      <button type="button" (click)="openFilter()" class="filter-btn btn btn-info"><h5><i class="glyphicon glyphicon-filter"></i> แก้ไขข้อมูล&nbsp;&nbsp;</h5></button>
      @if (cf.form()?.JobType === '1' && items().length > 0) {
        <button type="button" (click)="compare()" class="compare-btn btn btn-warning"><h5><i class="fa fa-reorder"></i> เปรียบเทียบแบบประกัน&nbsp;&nbsp;</h5></button>
      }

      <div class="container-fluid"><div class="container">
        @for (row of rowNos(); track row) {
          <div class="row">
            @for (item of itemsInRow(row); track item.PackageKey) {
              <div class="col-md-4">
                <div class="pol-box">
                  <div class="bs-example-bg-classes" style="right:10px;top:20px;position:absolute"><p class="bg-primary">&nbsp;&nbsp;{{ item.CampaignCode }}&nbsp;&nbsp;</p></div>
                  <div class="row">
                    <h4 class="text-blue"><strong>{{ item.PolTypeName }}</strong></h4>
                    <h3 class="pull-right"><strong class="text-yellow">{{ item.PremStm }}</strong> บาท</h3>
                  </div>
                  <div class="row"><div class="table-responsive">
                    <table class="table table-striped"><tbody>
                      <tr><td>ประเภทการซ่อม</td><td colspan="2">{{ item.RenovType }}</td></tr>
                      <tr><td>ทุนประกันภัย</td><td>&nbsp;{{ item.SumInsure | number: '1.0-0' }}</td><td>บาท</td></tr>
                      <tr><td>สูญหายไฟไหม้</td><td>&nbsp;{{ item.FTSI }}</td><td>บาท</td></tr>
                      <tr><td>เสียหายต่อชีวิต</td><td>&nbsp;{{ item.TPBI_PerPerson }}</td><td>บาท/คน</td></tr>
                      <tr><td>เสียหายต่อชีวิต</td><td>&nbsp;{{ item.TPBI_PerTime }}</td><td>บาท/ครั้ง</td></tr>
                      <tr><td>ความเสียหายต่อทรัพย์สิน</td><td>&nbsp;{{ item.TPPD }}</td><td>บาท</td></tr>
                      <tr><td>ความเสียหายส่วนแรก</td><td>&nbsp;{{ item.Deduct_Schuldig }}</td><td>บาท/ครั้ง</td></tr>
                      @if (item.Burglary > 0) { <tr class="text-green"><td>โจรกรรมทรัพย์สินส่วนบุคคล</td><td>&nbsp;{{ item.Burglary | number }}</td><td>บาท/ปี</td></tr> }
                      @if (item.CampaignCode === '2PCARE') { <tr class="text-green"><td>เงินชดเชยปลอบขวัญ</td><td>&nbsp;1,000</td><td>บาท/ครั้ง</td></tr> }
                      @if (item.CampaignCode === 'KB2PG') { <tr class="text-green"><td colspan="3">การันตีคืนเงิน 30% กรณีไม่มีเคลมหรือเคลมเป็นฝ่ายถูก</td></tr> }
                    </tbody></table>
                  </div></div>
                  <div class="row"><div class="col-md-12">
                    @if (cf.form()?.JobType === '1') {
                      <div class="pull-left">
                        <p></p>
                          <div class="checkbox">
                            <label>
                              <input [name]="'cmp' + item.PackageKey" [(ngModel)]="item.IsCompare" type="checkbox" class="chb-compare">&nbsp;<span>เปรียบเทียบ</span>
                            </label>
                          </div>
                        <p></p>
                      </div>
                    }
                    <div>
                      <button type="button" (click)="buy(item)" class="blue-black pull-right" style="margin-top:20px">
                        @if (cf.form()?.JobType === '1') { <span>สร้างใบคำขอเพื่อชำระเงิน!</span> } @if (cf.form()?.JobType === '2') { <span>สร้างใบข้อเสนอสินเชื่อรถยนต์!</span> } <i class="fa fa-shopping-cart"></i>
                      </button>
                      @if (cf.form()?.JobType === '1') {
                        <button type="button" (click)="createQuotation(item)" [disabled]="creating()" class="quotation-btn btn btn-danger pull-right" style="margin-top:5px">
                          <h5>บันทึก / พิมพ์ใบเสนอราคา <i class="glyphicon glyphicon-print"></i></h5></button>
                      }
                    </div>
                  </div></div>
                </div>
              </div>
            }
          </div>
        }
      </div></div>
      <p>&nbsp;</p>

    <style>.page-checkcar .modal-dialog { width: 90%; }</style>
    <div id="modalFilter" class="modal fade bs-example-modal-lg" [class.in]="showFilter()" [style.display]="showFilter() ? 'block' : 'none'" tabindex="-1" role="dialog">
      <div class="modal-dialog modal-lg" role="document">
        <div class="modal-content">
          <div class="modal-header">
            <button type="button" class="close" (click)="closeFilter()" aria-label="Close"><span aria-hidden="true">&times;</span></button>
            <h4 class="modal-title">แก้ไขข้อมูล</h4>
          </div>
          <div class="modal-body">
            @if (cf.form(); as f) {
              <form class="get-in-touch-form" novalidate="novalidate">
                <h3><span class="text-danger">*</span> เลือกประเภทประกันภัยรถยนต์</h3>
                <div class="row" style="margin-bottom:0">
                  <div class="col-sm-7">
                    <div class="well" [ngClass]="f.JobType === '1' ? 'well-blue' : 'well-gray'" (click)="cf.jobTypeChanged('1')" style="cursor:pointer;margin-bottom:5px">
                      <div class="form-inline">
                        <label class="radio iradio">
                          <input type="radio" name="fjob" value="1" [checked]="f.JobType === '1'" />&nbsp;&nbsp;งานประกันภัยรถยนต์สำหรับลูกค้าทั่วไป
                        </label>
                      </div>
                    </div>
                  </div>
                  <div class="col-sm-5">
                    <div class="well" [ngClass]="f.JobType === '2' ? 'well-blue' : 'well-gray'" (click)="cf.jobTypeChanged('2')" style="cursor:pointer;margin-bottom:5px">
                      <div class="form-inline">
                        <label class="radio iradio">
                          <input type="radio" name="fjob" value="2" [checked]="f.JobType === '2'" />&nbsp;&nbsp;งานประกันภัยรถยนต์สำหรับลูกค้าโอนเล่มสินเชื่อเงินให้ใจ
                        </label>
                      </div>
                    </div>
                  </div>
                </div>
                <div class="text-danger" style="margin-top:0">
                  <strong>"สำหรับรถยนต์ป้ายแดง (ใช้น้ำมัน) ปีที่จดทะเบียน {{ year }} กรุณาติดต่อผู้ดูแลพื้นที่ของ MTI"</strong>
                </div>
                <div class="row">
                  <div class="col-sm-7">
                    <p>&nbsp;</p>
                    @for (b of shortcuts; track b) {
                      <a (mouseenter)="hover.set(b)" (mouseleave)="hover.set('')">
                        <img [src]="'/assets/mti/images/icon-' + b + (hover() === b ? '-over' : '') + '.png'" [alt]="b" (click)="cf.pickBrandShortcut(b)" style="cursor:pointer" />
                      </a>
                    }
                  </div>
                  <div class="col-sm-5">
                    <h3><span class="text-danger">*</span> ประเภทรถการใช้งาน</h3>
                    <div class="well" style="padding-bottom: 5px">
                      <div class="form-inline">
                        <label class="radio iradio">
                          <input type="radio" name="fcarUse" value="1" checked /> รถยนต์ส่วนบุคคล
                        </label>
                        <p></p>
                      </div>
                    </div>
                  </div>
                </div>
                <p></p>
                <app-car-form-fields />
                <div class="row">
                  <div class="col-sm-3">
                    <label>@if (cf.sumInsureLoading()) { <i class="glyphicon glyphicon-refresh spinning"></i> } <strong class="text-blue">{{ cf.sumInsureLoading() ? 'ค้นหาทุนประกัน' : 'ทุนประกัน' }}</strong></label>
                    <select name="fsum" class="form-control" [disabled]="cf.sumInsureLoading()" [ngModel]="f.SumInsure ?? ''" (ngModelChange)="setSumInsure($event)">
                      <option value="">--- ไม่ระบุ ---</option>
                      @for (v of sumInsureOptions(); track v) { <option [value]="'' + v">{{ v | number: '1.0-0' }}</option> }
                    </select>
                  </div>
                  <div class="col-sm-1">
                  </div>
                  <div class="col-sm-8">
                    <button type="button" class="btn btn-danger pull-right" (click)="closeFilter()"><h5><i class="fa fa-close"></i> ปิดหน้าต่าง&nbsp;&nbsp;</h5></button>
                  </div>
                </div>
              </form>
            }
            <p>&nbsp;</p>
          </div>
        </div>
      </div>
    </div>
    @if (showFilter()) { <div class="modal-backdrop fade in" (click)="closeFilter()"></div> }
    </div>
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
  readonly showFilter = signal(false);
  readonly creating = signal(false);
  protected readonly auth = inject(AuthService);
  private readonly filterSvc = inject(FilterService);
  private reqId = 0;
  readonly rowNos = computed(() => [...new Set(this.items().map(i => i.No))]);
  itemsInRow(n: number) { return this.items().filter(i => i.No === n); }
  /** ตัวเลือกทุนประกันจากผลที่ค้นหา (ไม่ซ้ำ เรียงน้อยไปมาก) */
  readonly sumInsureOptions = computed(() => [...new Set(this.cf.sumInsures().map(i => i.SumInsure))]);
  readonly shortcuts = Object.keys(BRAND_SHORTCUTS);
  readonly hover = signal('');
  readonly year = new Date().getFullYear();
  setSumInsure(v: string) { const f = this.cf.form(); if (f) { f.SumInsure = v; void this.search(); } }
  /** ปิดหน้าต่างแก้ไขข้อมูลแล้วค้นหาใหม่ (เว็บเดิมค้นหาใหม่ทุกครั้งที่เปลี่ยนค่าในหน้าต่างนี้) */
  async closeFilter() { this.showFilter.set(false); document.body.classList.remove('modal-open'); await this.search(); }
  openFilter() { this.showFilter.set(true); document.body.classList.add('modal-open'); }

  /** บันทึกใบเสนอราคาจากแบบที่เลือก (แทน Reports/Quotation.aspx เดิม) แล้วเปิด Document Viewer */
  async createQuotation(item: SearchItem) {
    const f = this.cf.form() as unknown as Record<string, string> | null;
    if (!f) return;
    this.creating.set(true);
    const win = window.open('', '_blank');
    try {
      const res = await this.api.post<ApiResult & { QuotationNo?: string }>('/CheckCar/Quotation_Create', {
        coverage: item.BuyKey, carBrand: f['CarBrand'], carBrandName: f['CarBrandName'], carModel: f['CarModel'], carModelName: f['CarModelName'],
        carYear: f['CarYear'], engineSize: f['EngineSize'], carProv: f['CarProv'], doorSize: f['DoorSize'], transmission: f['Transmission'], fuelType: f['FuelType'],
      });
      if (!this.session.check(res)) { win?.close(); return; }
      if (res.Action && res.QuotationNo) {
        const u = '/report-viewer/quotation/' + encodeURIComponent(res.QuotationNo);
        if (win) win.location.href = u; else window.open(u, '_blank');
        await this.dialog.success('สร้างใบเสนอราคาเลขที่ ' + res.QuotationNo + ' เรียบร้อยแล้ว');
      } else { win?.close(); await this.dialog.error(res.Message ?? 'สร้างใบเสนอราคาไม่สำเร็จ'); }
    } catch (e) { win?.close(); throw e; }
    finally { this.creating.set(false); }
  }

  async ngOnInit() {
    await this.cf.init(this.key() ? decodeURIComponent(this.key()!) : undefined);
    await this.search();
  }

  async search() {
    const f = this.cf.form();
    if (!f || !this.cf.isReadyForSearch()) return;
    this.filterSvc.setData(f);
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
