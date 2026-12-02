import { Component, inject, OnInit, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ApiResult, ApiService } from '../../core/api.service';
import { DialogService } from '../../core/dialog.service';
import { parseAppDate } from '../../core/dates';
import { SessionService } from '../../core/session.service';
import { Pager } from '../../shared/pager';

interface QuotationRow {
  QuoKey: string; QuotationNo: string; QuotationDate: string; CarBrandName: string; CarModelName: string;
  CarYear: string; AgentGroupName: string; EmployeeCode: string; PackageList: string[];
}

@Component({
  selector: 'app-quotation',
  imports: [FormsModule, Pager],
  template: `
    <h2>รายการข้อเสนอ</h2>
    <form class="toolbar" (ngSubmit)="search()">
      <input name="q" [(ngModel)]="textSearch" placeholder="ค้นหา" />
      <label>ตั้งแต่ <input name="s" [(ngModel)]="startDate" placeholder="dd/MM/yyyy" /></label>
      <label>ถึง <input name="e" [(ngModel)]="endDate" placeholder="dd/MM/yyyy" /></label>
      <button type="submit">ค้นหา</button>
    </form>
    <table class="grid">
      <thead><tr><th>สร้างรายการ</th><th>ประเภทงาน</th><th>เลขที่ข้อเสนอ</th><th>ข้อมูลรถ</th><th>สาขา</th><th>รหัสพนักงาน</th><th></th></tr></thead>
      <tbody>
        @for (q of rows(); track q.QuoKey) {
          <tr>
            <td>{{ q.QuotationDate }}</td><td>Non Car to cash</td><td>{{ q.QuotationNo }}</td>
            <td>{{ q.CarBrandName }} {{ q.CarModelName }} {{ q.CarYear }}</td><td>{{ q.AgentGroupName }}</td><td>{{ q.EmployeeCode }}</td>
            <td class="actions">
              <a class="btn" [href]="'/Member/Quotation_Pdf?no=' + encode(q.QuotationNo)" target="_blank" rel="noopener">พิมพ์ PDF</a>
              <button type="button" class="danger" (click)="remove(q)">ลบ</button>
            </td>
          </tr>
        } @empty { <tr><td colspan="7">ไม่พบรายการ</td></tr> }
      </tbody>
    </table>
    <app-pager [page]="page()" [pageSize]="pageSize" [total]="total()" (pageChange)="goPage($event)" />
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

  ngOnInit() { return this.load(); }
  search() {
    if ((this.startDate && !parseAppDate(this.startDate)) || (this.endDate && !parseAppDate(this.endDate)))
      return void this.dialog.warning('โปรดระบุวันที่ให้ถูกต้อง (dd/MM/yyyy)');
    this.page.set(1); return this.load();
  }
  goPage(p: number) { this.page.set(p); return this.load(); }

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
