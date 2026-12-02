import { Component, inject, input, OnInit, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ApiResult, ApiService } from '../../core/api.service';
import { DialogService } from '../../core/dialog.service';
import { SessionService } from '../../core/session.service';
import { Pager } from '../../shared/pager';

interface ReportRow {
  No: number; PolOrderKey: string; JobType: string; CreateDate: string; InsuredBranchName: string; SaleCode: string;
  QNumPremium: string; PropId: string; OrderStatusText: string; CampaignName: string; OrderPrice: string;
  CustName: string; CoverDate: string; SaleType: string;
}

/** "2026-12-02" (ช่องเลือกวันที่ของเบราว์เซอร์) → "02/12/2569" (รูปแบบ พ.ศ. ที่เซิร์ฟเวอร์ใช้) */
function toThaiDate(iso: string): string {
  if (!iso) return '';
  const [y, m, d] = iso.split('-');
  return `${d}/${m}/${Number(y) + 543}`;
}

@Component({
  selector: 'app-report-order',
  imports: [FormsModule, Pager],
  template: `
    <h2>รายงานใบคำขอ</h2>

    <form (ngSubmit)="search()" class="report-filter">
      <div class="row">
        <div class="col-sm-3">
          <label>ประเภทงาน</label>
          <select name="job" class="form-control" [(ngModel)]="f.searchJob" (ngModelChange)="search()">
            <option value="1">Non Car to cash</option>
            <option value="2">Car to cash (K-Car)</option>
          </select>
        </div>
        <div class="col-sm-3">
          <label>ค้นหาโดย</label>
          <select name="type" class="form-control" [(ngModel)]="f.searchType">
            <option value="">-- ทั้งหมด --</option>
            <option value="1">เลขที่เสนอราคา</option>
            <option value="2">เลขที่ใบคำขอ</option>
            <option value="3">รหัสพนักงาน</option>
            <option value="4">ชื่อ-นามสกุลผู้เอาประกัน</option>
          </select>
        </div>
        <div class="col-sm-6">
          <label>คำค้นหา</label>
          <input name="text" class="form-control" [(ngModel)]="f.textSearch" [disabled]="!f.searchType"
                 [placeholder]="f.searchType ? 'พิมพ์คำที่ต้องการค้นหา' : 'เลือกช่อง ค้นหาโดย ก่อน'" />
        </div>
      </div>

      <div class="row">
        <div class="col-sm-3">
          <label>ช่วงเวลา</label>
          <select name="dt" class="form-control" [(ngModel)]="f.dateType">
            <option value="">-- ไม่ระบุ --</option>
            <option value="1">วันที่สร้างรายการ</option>
            <option value="2">วันที่เริ่มคุ้มครอง</option>
          </select>
        </div>
        <div class="col-sm-3">
          <label>ตั้งแต่วันที่</label>
          <input name="s" type="date" class="form-control" [(ngModel)]="start" [disabled]="!f.dateType" />
        </div>
        <div class="col-sm-3">
          <label>ถึงวันที่</label>
          <input name="e" type="date" class="form-control" [(ngModel)]="end" [disabled]="!f.dateType" [min]="start" />
        </div>
        <div class="col-sm-3">
          <label>วิธีเสนอขาย</label>
          <select name="sale" class="form-control" [(ngModel)]="f.saleType">
            <option value="">-- ทั้งหมด --</option>
            <option value="1">สาขาธนาคาร</option>
            <option value="2">นอกสถานที่ของธนาคาร</option>
          </select>
        </div>
      </div>

      <div class="report-actions">
        <button type="submit" [disabled]="busy()"><i class="fa fa-search"></i> {{ busy() ? 'กำลังค้นหา...' : 'ค้นหา' }}</button>
        <button type="button" class="secondary" (click)="clear()">ล้างค่า</button>
        <a class="btn secondary" [href]="exportUrl()" target="_blank" rel="noopener"><i class="fa fa-file-excel-o"></i> ส่งออก Excel</a>
      </div>
    </form>

    <div class="table-wrap">
      <table class="grid">
        <thead><tr><th>ลำดับ</th><th>ประเภทงาน</th><th>วันที่สร้าง</th><th>สาขา</th><th>รหัสพนักงาน</th><th>เลขที่ข้อเสนอ</th><th>เลขที่ใบคำขอ</th>
          <th>สถานะ</th><th>ประเภทกรมธรรม์</th><th>เบี้ยประกันภัย</th><th>ชื่อผู้เอาประกัน</th><th>วันที่คุ้มครอง</th><th>วิธีเสนอขาย</th><th></th></tr></thead>
        <tbody>
          @for (r of rows(); track r.PolOrderKey) {
            <tr>
              <td>{{ r.No }}</td><td>{{ r.JobType }}</td><td>{{ r.CreateDate }}</td><td>{{ r.InsuredBranchName }}</td><td>{{ r.SaleCode }}</td>
              <td>{{ r.QNumPremium }}</td><td>{{ r.PropId }}</td><td>{{ r.OrderStatusText }}</td><td>{{ r.CampaignName }}</td>
              <td class="num">{{ r.OrderPrice }}</td><td>{{ r.CustName }}</td><td>{{ r.CoverDate }}</td><td>{{ r.SaleType }}</td>
              <td><a class="btn" [href]="'/Reports/Preview?report=rp_order&id=' + enc(r.PolOrderKey)" target="_blank" rel="noopener">พิมพ์</a></td>
            </tr>
          } @empty {
            <tr><td colspan="14" class="empty">{{ busy() ? 'กำลังโหลด...' : 'ไม่พบข้อมูล' }}</td></tr>
          }
        </tbody>
      </table>
    </div>
    <app-pager [page]="page()" [pageSize]="pageSize" [total]="total()" (pageChange)="goPage($event)" />
  `,
})
export class ReportOrder implements OnInit {
  private readonly api = inject(ApiService);
  private readonly dialog = inject(DialogService);
  private readonly session = inject(SessionService);

  /** จาก route /report-order/:jobType  ('k-car' = งาน K-Car) */
  readonly jobType = input<string | undefined>();
  readonly pageSize = 10;
  readonly page = signal(1);
  readonly total = signal(0);
  readonly busy = signal(false);
  readonly rows = signal<ReportRow[]>([]);
  enc = encodeURIComponent;
  start = ''; end = '';
  f = { searchJob: '1', searchType: '', textSearch: '', dateType: '', saleType: '' };

  ngOnInit() {
    if (this.jobType() !== undefined) this.f.searchJob = this.jobType() === 'k-car' ? '2' : '1';
    return this.search();           // เปิดหน้ามาแล้วแสดงรายการทันที ไม่ต้องกรอกเงื่อนไขก่อน
  }

  clear() {
    this.f = { ...this.f, searchType: '', textSearch: '', dateType: '', saleType: '' };
    this.start = this.end = '';
    return this.search();
  }

  /** ตรวจเท่าที่จำเป็นจริง ๆ และเลือกค่าเริ่มต้นให้อัตโนมัติ (ผู้ใช้ไม่ต้องกรอกครบทุกช่อง) */
  async search() {
    if (this.f.searchType && !this.f.textSearch.trim()) return void this.dialog.warning('โปรดพิมพ์คำค้นหา');
    if ((this.start || this.end) && !this.f.dateType) this.f.dateType = '1';
    if (this.f.dateType && !this.start && !this.end) return void this.dialog.warning('โปรดเลือกวันที่');
    if (this.f.dateType && this.start && this.end && this.end < this.start) return void this.dialog.warning('วันที่สิ้นสุดต้องไม่ก่อนวันที่เริ่มต้น');
    if (this.f.dateType && this.start && !this.end) this.end = this.start;
    if (this.f.dateType && this.end && !this.start) this.start = this.end;
    this.page.set(1);
    await this.load();
  }
  goPage(p: number) { this.page.set(p); return this.load(); }

  private query() {
    return {
      searchType: this.f.searchType, textSearch: this.f.searchType ? this.f.textSearch.trim() : '', dateType: this.f.dateType,
      startDate: this.f.dateType ? toThaiDate(this.start) : '', endDate: this.f.dateType ? toThaiDate(this.end) : '', saleType: this.f.saleType,
    };
  }

  exportUrl(): string {
    const q = { ...this.query(), jobType: this.f.searchJob };
    const p = new URLSearchParams(q as Record<string, string>).toString();
    return (this.f.searchJob === '2' ? '/Member/ReportOrder_ExportKCarData?' : '/Member/ReportOrder_ExportData?') + p;
  }

  private async load() {
    this.busy.set(true);
    try {
      const res = await this.api.post<ApiResult<ReportRow[]>>('/Member/ReportOrder_GetData',
        { searchJob: this.f.searchJob, ...this.query(), pageSize: this.pageSize, pageNumber: this.page() });
      if (!this.session.check(res)) return;
      this.rows.set(res.Data ?? []);
      this.total.set(res.TotalCount ?? 0);
    } catch { await this.dialog.error('โหลดข้อมูลไม่สำเร็จ'); }
    finally { this.busy.set(false); }
  }
}
