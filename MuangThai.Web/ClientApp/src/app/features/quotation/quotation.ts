import { ChangeDetectionStrategy, Component, inject, OnInit, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { DxDataGridModule } from 'devextreme-angular/ui/data-grid';
import { DxTemplateModule } from 'devextreme-angular/core';
import { ApiResult, ApiService, url } from '../../core/api.service';
import { DialogService } from '../../core/dialog.service';
import { parseAppDate } from '../../core/dates';
import { ensureDxStyles } from '../../core/dx-styles';
import { SessionService } from '../../core/session.service';
import { MemPage } from '../../shared/mem-page';
import { ThaiDatepicker } from '../../shared/thai-datepicker';
import { Pager } from '../../shared/pager';

interface QuotationRow {
  QuoKey: string; QuotationNo: string; QuotationDate: string; CarBrandName: string; CarModelName: string;
  CarYear: string; AgentGroupName: string; EmployeeCode: string; PackageList: string[];
}

/** หน้า "ข้อมูลเสนอราคา" — โครง/ตารางเดียวกับ Views/Member/Quotation.cshtml เดิม (DevExtreme DataGrid) */
@Component({
  selector: 'app-quotation',
  changeDetection: ChangeDetectionStrategy.Default,
  imports: [FormsModule, DxDataGridModule, DxTemplateModule, MemPage, Pager, ThaiDatepicker],
  template: `
    <app-mem-page title="ข้อมูลเสนอราคา" icon="fa-tasks">
      <div class="pol-box">
        <form class="form-horizontal" autocomplete="off" (ngSubmit)="search()">
          <div class="row"><div class="col-sm-12">
            <div class="form-group form-sm">
              <label class="col-sm-2 control-label">วันที่สร้างรายการ :</label>
              <div class="col-sm-6"><div class="row">
                <div class="col-sm-6"><div class="input-group"><span class="input-group-addon">วันที่เริ่ม</span>
                  <input name="s" [(ngModel)]="startDate" type="text" class="form-control datepicker" autocomplete="off"></div></div>
                <div class="col-sm-6"><div class="input-group"><span class="input-group-addon">สิ้นสุด</span>
                  <input name="e" [(ngModel)]="endDate" type="text" class="form-control datepicker" autocomplete="off"></div></div>
              </div></div>
            </div>
            <div class="form-group form-sm">
              <label class="col-sm-2 control-label">เลขที่ข้อเสนอ :</label>
              <div class="col-sm-4"><input name="q" [(ngModel)]="textSearch" type="text" class="form-control" autocomplete="off"></div>
              <div class="col-sm-2"><div class="form-group form-sm"><div class="col-sm-8">
                <button type="submit" class="btn btn-success"><i class="fa fa-search"></i> ค้นหาข้อมูล</button>
              </div></div></div>
            </div>
          </div></div>
        </form>
      </div>

      <div class="pol-box">
        <div class="row">
          <div class="col-md-3">
            @if (rows().length > 0) { <p><button type="button" (click)="exportExcel()" class="btn btn-warning"><i class="fa fa-file-excel-o"></i> Export to Excel</button></p> }
          </div>
          <div class="col-md-9">
            <span style="color:red" class="pull-right">หมายเหตุ: งานประกันภัยรถยนต์สำหรับลูกค้าโอนเล่มสินเชื่อเงินให้ใจ สามารถตรวจสอบรายงานได้ที่เมนู "<strong>รายงานการขาย</strong>"</span>
          </div>
        </div>
        <div class="table-responsive">
          <dx-data-grid [dataSource]="rows()" keyExpr="QuoKey" [showBorders]="true" [columnAutoWidth]="true"
                        [rowAlternationEnabled]="true" [focusedRowEnabled]="true" [paging]="{ pageSize: 15 }">
            <dxi-column dataField="QuotationDate" caption="สร้างรายการ" />
            <dxi-column dataField="QuotationNo" caption="ข้อเสนอ" />
            <dxi-column caption="ประเภทงาน" cellTemplate="cellJob" />
            <dxi-column dataField="QuotationNo" caption="เลขที่ข้อเสนอ" />
            <dxi-column caption="ข้อมูลรถ" cellTemplate="cellCar" />
            <dxi-column dataField="AgentGroupName" caption="สาขา" />
            <dxi-column dataField="EmployeeCode" caption="รหัสพนักงาน" />
            <dxi-column caption="#" cellTemplate="cellManage" />
            <div *dxTemplate="let cell of 'cellJob'">Non Car to cash</div>
            <div *dxTemplate="let cell of 'cellCar'">{{ cell.data.CarBrandName }} {{ cell.data.CarModelName }} {{ cell.data.CarYear }}</div>
            <div *dxTemplate="let cell of 'cellManage'">
              <a class="btn btn-sm btn-primary" [href]="'/report-viewer/quotation/' + encode(cell.data.QuotationNo)" target="_blank" rel="noopener"><i class="glyphicon glyphicon-edit"></i> ใบเสนอราคา</a>
              <a class="btn btn-sm btn-success" [href]="'/compare/1/null/' + encode(cell.data.QuotationNo)" target="_blank" rel="noopener"><i class="glyphicon glyphicon-edit"></i> ลงทะเบียน</a>
              <button type="button" class="btn btn-sm btn-danger" (click)="remove(cell.data)"><i class="glyphicon glyphicon-edit"></i> ลบรายการ</button>
            </div>
          </dx-data-grid>
        </div>
        <app-pager [page]="page()" [pageSize]="pageSize" [total]="total()" (pageChange)="goPage($event)" />
      </div>
    </app-mem-page>
  `,
})
export class Quotation implements OnInit {
  private readonly api = inject(ApiService);
  private readonly dialog = inject(DialogService);
  private readonly session = inject(SessionService);

  readonly pageSize = 10;
  readonly page = signal(1);
  readonly total = signal(0);
  readonly rows = signal<QuotationRow[]>([]);
  textSearch = ''; startDate = ''; endDate = '';
  encode = encodeURIComponent;

  ngOnInit() { ensureDxStyles(); return this.load(); }
  search() {
    if ((this.startDate && !parseAppDate(this.startDate)) || (this.endDate && !parseAppDate(this.endDate)))
      return void this.dialog.warning('โปรดระบุวันที่ให้ถูกต้อง (dd/MM/yyyy)');
    this.page.set(1); return this.load();
  }
  goPage(p: number) { this.page.set(p); return this.load(); }

  exportExcel() {
    const q = new URLSearchParams({ textSearch: this.textSearch, startDate: this.startDate, endDate: this.endDate });
    window.location.href = url('/Member/ReportQuotation_ExportData') + '?' + q.toString();
  }

  private async load() {
    const res = await this.api.post<ApiResult<QuotationRow[]>>('/Member/Quotation_GetData', {
      textSearch: this.textSearch, startDate: this.startDate, endDate: this.endDate, pageSize: this.pageSize, pageNumber: this.page(),
    });
    if (!this.session.check(res)) return;
    this.rows.set(res.Data ?? []);
    this.total.set(res.TotalCount ?? 0);
  }

  async remove(q: QuotationRow) {
    if (!(await this.dialog.confirm('ยืนยันการลบข้อมูล', 'คุณต้องการลบรายการที่เลือกใช่หรือไม่ ?'))) return;
    const res = await this.api.post<ApiResult>('/Member/Quotation_Delete', { key: q.QuoKey });
    if (!this.session.check(res)) return;
    if (res.Action) await this.load(); else await this.dialog.error(res.Message ?? 'ลบไม่สำเร็จ');
  }
}
