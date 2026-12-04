import { ChangeDetectionStrategy, Component, inject, input, OnInit, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ApiResult, ApiService } from '../../core/api.service';
import { DialogService } from '../../core/dialog.service';
import { SessionService } from '../../core/session.service';
import { DxDataGridModule } from 'devextreme-angular/ui/data-grid';
import { DxTemplateModule } from 'devextreme-angular/core';
import { parseAppDate } from '../../core/dates';
import { ensureDxStyles } from '../../core/dx-styles';
import { LegacyPageService } from '../../core/legacy';
import { MemPage } from '../../shared/mem-page';
import { ThaiDatepicker } from '../../shared/thai-datepicker';
import { Pager } from '../../shared/pager';

interface ReportRow {
  No: number; PolOrderKey: string; JobType: string; CreateDate: string; InsuredBranchName: string; SaleCode: string;
  QNumPremium: string; PropId: string; OrderStatusText: string; CampaignName: string; OrderPrice: string;
  CustName: string; CoverDate: string; SaleType: string;
}

/** "2026-12-02" (ช่องเลือกวันที่ของเบราว์เซอร์) → "02/12/2569" (รูปแบบ พ.ศ. ที่เซิร์ฟเวอร์ใช้) */
function toThaiDate(v: string): string { return v ?? ''; }   // ช่องวันที่เป็นรูปแบบ dd/MM/พ.ศ. อยู่แล้ว (ปฏิทิน jQuery UI แบบเดิม)

@Component({
  selector: 'app-report-order',
  changeDetection: ChangeDetectionStrategy.Default,
  imports: [FormsModule, Pager, MemPage, DxDataGridModule, DxTemplateModule, ThaiDatepicker],
  template: `
    <app-mem-page>
      <div class="row">
        <div class="col-sm-8"><h3 class="text-blue"><i class="fa fa-tasks"></i> รายงานการขาย</h3></div>
        <div class="col-sm-4"></div>
      </div>
      <div class="pol-box">
        <form class="form-horizontal" autocomplete="off" (ngSubmit)="search()">
          <div class="row">
            <div class="col-sm-4"><div class="form-group form-sm">
              <label class="col-sm-4 control-label">ประเภทงาน :</label>
              <div class="col-sm-8"><select name="job" class="form-control" [(ngModel)]="f.searchJob" >
                <option value="1">Non Car to cash</option><option value="2">Car to cash</option></select></div>
            </div></div>
            <div class="col-sm-4"><div class="form-group form-sm">
              <label class="col-sm-4 control-label">ค้นหาโดย :</label>
              <div class="col-sm-8"><select name="type" class="form-control" [(ngModel)]="f.searchType">
                <option value="">--- เลือก ---</option><option value="1">เลขที่เสนอราคา</option><option value="2">เลขที่ใบคำขอ</option>
                <option value="3">รหัสพนักงาน</option><option value="4">ชื่อ-นามสกุลผู้เอาประกัน</option></select></div>
            </div></div>
            <div class="col-sm-4"><div class="form-group form-sm">
              <label class="col-sm-4 control-label">คำค้นหา :</label>
              <div class="col-sm-8"><input name="text" type="text" class="form-control" autocomplete="off" [(ngModel)]="f.textSearch"></div>
            </div></div>
          </div>
          <div class="row">
            <div class="col-sm-4"><div class="form-group form-sm">
              <label class="col-sm-4 control-label">ช่วงเวลา :</label>
              <div class="col-sm-8"><select name="dt" class="form-control" [(ngModel)]="f.dateType">
                <option value="">-- ไม่ระบุ --</option><option value="1">วันที่สร้างรายการ</option><option value="2">วันที่เริ่มคุ้มครอง</option></select></div>
            </div></div>
            <div class="col-sm-4"><div class="form-group form-sm">
              <label class="col-sm-4 control-label">วันที่เริ่ม :</label>
              <div class="col-sm-8"><input name="s" type="text" class="form-control datepicker" autocomplete="off" [(ngModel)]="start"></div>
            </div></div>
            <div class="col-sm-4"><div class="form-group form-sm">
              <label class="col-sm-4 control-label">วันที่สิ้นสุด :</label>
              <div class="col-sm-8"><input name="e" type="text" class="form-control datepicker" autocomplete="off" [(ngModel)]="end"></div>
            </div></div>
          </div>
          <div class="row">
            <div class="col-sm-6"><div class="form-group form-sm">
              <label class="col-sm-5 control-label">วิธีการเสนอขายกรมธรรม์ :</label>
              <div class="col-sm-7"><select name="sale" class="form-control" [(ngModel)]="f.saleType">
                <option value="">-- ทั้งหมด --</option><option value="1">สาขาธนาคาร</option><option value="2">นอกสถานที่ของธนาคาร</option></select></div>
            </div></div>
          </div>
          <div class="row">
            <div class="col-sm-12 text-center">
              <button type="submit" class="btn btn-success" [disabled]="busy()">
                @if (busy()) { <i class="glyphicon glyphicon-refresh spinning"></i> } @else { <i class="glyphicon glyphicon-search"></i> }
                {{ busy() ? 'กำลังค้นหาข้อมูล' : 'ค้นหาข้อมูล' }}</button>
            </div>
          </div>
        </form>
      </div>

      <div class="pol-box">
        @if (rows().length > 0) { <p><a class="btn btn-warning" [href]="exportUrl()" target="_blank" rel="noopener"><i class="fa fa-file-excel-o"></i> Export to Excel</a></p> }
        <div class="table-responsive">
          <dx-data-grid [dataSource]="rows()" keyExpr="PolOrderKey" [showBorders]="true" [columnAutoWidth]="true"
                        [rowAlternationEnabled]="true" [focusedRowEnabled]="true" [paging]="{ pageSize: 15 }">
            <dxi-column dataField="No" caption="ลำดับ" />
            <dxi-column caption="" cellTemplate="cellView" />
            <dxi-column dataField="JobType" caption="ประเภทงาน" />
            <dxi-column dataField="CreateDate" caption="วันที่สร้าง" />
            <dxi-column dataField="InsuredBranchName" caption="สาขา" />
            <dxi-column dataField="SaleCode" caption="รหัสพนักงาน" />
            <dxi-column dataField="QNumPremium" caption="เลขที่ข้อเสนอ" />
            <dxi-column dataField="PropId" caption="เลขที่ใบคำขอ" />
            <dxi-column dataField="OrderStatusText" caption="สถานะ" />
            <dxi-column dataField="CampaignName" caption="ประเภทกรมธรรม์" />
            <dxi-column dataField="OrderPrice" caption="เบี้ยประกันภัย" alignment="right" />
            <dxi-column dataField="CustName" caption="ชื่อผู้เอาประกัน" />
            <dxi-column dataField="CoverDate" caption="วันที่คุ้มครอง" />
            <dxi-column dataField="SaleType" caption="วิธีการเสนอขายกรมธรรม์" />
            <div *dxTemplate="let cell of 'cellView'">
              <a [href]="'/report-viewer/policy-order/' + enc(cell.data.PolOrderKey)" class="btn btn-info btn-xs" target="_blank" rel="noopener"><i class="fa fa-search"></i></a>
            </div>
          </dx-data-grid>
        </div>
        <app-pager [page]="page()" [pageSize]="pageSize" [total]="total()" (pageChange)="goPage($event)" />
      </div>
    </app-mem-page>
  `,
})
export class ReportOrder implements OnInit {
  private readonly api = inject(ApiService);
  private readonly dialog = inject(DialogService);
  private readonly session = inject(SessionService);
  private readonly pageService = inject(LegacyPageService);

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
    ensureDxStyles();
    if (this.jobType() !== undefined) this.f.searchJob = this.jobType() === 'k-car' ? '2' : '1';
    // เหมือนเว็บเดิม: เปิดหน้ามาแล้วยังไม่ค้นหา ต้องกดปุ่ม "ค้นหาข้อมูล" (ตารางแสดง No data)
  }

  /** เงื่อนไขตรวจก่อนค้นหา ตรงกับ btnSearchClick ใน controller MemReportOrder เดิมทุกข้อ */
  async search() {
    const f = this.f, st = this.start, en = this.end;
    const w = (m: string) => void this.dialog.warning(m);
    if (f.searchType === '' && f.textSearch === '' && f.dateType === '' && st === '' && en === '') return w('โปรดระบุรายการค้นหา');
    if (f.searchType !== '' && f.textSearch === '') return w('โปรดระบุคำค้นหา');
    if (f.textSearch !== '' && f.searchType === '') return w('โปรดระบุค้นหาโดย');
    if (f.dateType !== '' && (st === '' || en === '')) return w('โปรดระบุวันที่ให้ครบถ้วน');
    if (st !== '' && !this.pageService.isDateFormat(st)) return w('โปรดระบุวันที่เริ่มให้ถูกต้อง');
    if (en !== '' && !this.pageService.isDateFormat(en)) return w('โปรดระบุวันที่เริ่มให้ถูกต้อง');
    if (f.dateType === '' && (st !== '' || en !== '')) return w('โปรดระบุประเภทช่วงเวลา');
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
      if ((res.Data ?? []).length === 0) void this.dialog.warning('ไม่พบข้อมูลที่ค้นหา');
    } catch { await this.dialog.error('โหลดข้อมูลไม่สำเร็จ'); }
    finally { this.busy.set(false); }
  }
}
