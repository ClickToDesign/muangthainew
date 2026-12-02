import { Component, inject, OnInit, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { ApiResult, ApiService } from '../../core/api.service';
import { DialogService } from '../../core/dialog.service';
import { SessionService } from '../../core/session.service';
import { isEmail } from '../../core/validators';
import { Pager } from '../../shared/pager';

export interface OrderRow {
  PolOrderID: number; PropId: string; QNumPremium: string; PolOrderKey: string; CreateDate: string; PolTypeAlias: string;
  CustName: string; OrderPrice: string; SaleCode: string; InsuredBranchName: string; IsEdit: boolean; IsDelete: boolean;
  OrderStatus: string; OrderStatusText: string; JobType: string; FilePath: string; UserStatus: string;
  FileResource: { FileID: number; FilePath: string; Description: string }[];
}
interface MailForm { From: string; To: string; Cc: string; Subject: string; Message: string; }

@Component({
  selector: 'app-order',
  imports: [FormsModule, Pager],
  template: `
    <h2>รายการใบคำขอ</h2>
    <form class="toolbar" (ngSubmit)="search()">
      <input name="q" [(ngModel)]="textSearch" placeholder="ค้นหา" />
      <button type="submit">ค้นหา</button>
    </form>

    <table class="grid">
      <thead><tr>
        <th>สร้างรายการ</th><th>ประเภทงาน</th><th>เลขที่ข้อเสนอ</th><th>เลขที่ใบคำขอ</th><th>สถานะ</th><th>ชื่อผู้เอาประกัน</th>
        <th>ประเภทกรมธรรม์</th><th>สาขา</th><th>รหัสพนักงาน</th><th>ราคา (บาท)</th><th>จัดการ</th>
      </tr></thead>
      <tbody>
        @for (o of rows(); track o.PolOrderID) {
          <tr>
            <td>{{ o.CreateDate }}</td>
            <td>{{ o.JobType === '2' ? 'Car to cash' : 'Non Car to cash' }}</td>
            <td>{{ o.QNumPremium }}</td>
            <td>{{ o.PropId }}</td>
            <td>{{ o.OrderStatusText }}</td>
            <td>{{ o.CustName }}</td>
            <td>{{ o.PolTypeAlias }}</td>
            <td>{{ o.InsuredBranchName }}</td>
            <td>{{ o.SaleCode }}</td>
            <td class="num">{{ o.OrderPrice }}</td>
            <td class="actions">
              @if (o.IsEdit) { <button type="button" (click)="edit(o)">แก้ไข</button> }
              <a class="btn" [href]="'/Reports/Preview?report=application&jobtype=' + o.JobType + '&id=' + enc(o.PolOrderKey)" target="_blank" rel="noopener">พิมพ์ใบคำขอ</a>
              <button type="button" (click)="openFiles(o)">ไฟล์แนบ ({{ o.FileResource.length }})</button>
              @if (o.QNumPremium) { <button type="button" (click)="openMail(o)">ส่งอีเมล์</button> }
              @if (o.IsEdit) { <button type="button" (click)="issuePolicy(o)">ออกกรมธรรม์</button> }
              @if (o.IsDelete) { <button type="button" class="danger" (click)="cancel(o)">ยกเลิก</button> }
            </td>
          </tr>
        } @empty {
          <tr><td colspan="11">ไม่พบรายการ</td></tr>
        }
      </tbody>
    </table>
    <app-pager [page]="page()" [pageSize]="pageSize" [total]="total()" (pageChange)="goPage($event)" />

    @if (fileOrder(); as fo) {
      <dialog open class="modal">
        <h3>ไฟล์แนบ — {{ fo.PropId }}</h3>
        <input type="file" (change)="upload($event, fo)" />
        <ul>
          @for (f of files(); track f.FileID) {
            <li>
              <a [href]="'/' + f.FilePath" target="_blank" rel="noopener">{{ f.Description || f.FilePath }}</a>
              <button type="button" class="danger" (click)="deleteFile(f.FileID, fo)">ลบ</button>
            </li>
          } @empty { <li>ไม่มีไฟล์</li> }
        </ul>
        <button type="button" (click)="fileOrder.set(null)">ปิด</button>
      </dialog>
    }

    @if (mailOrder(); as mo) {
      <dialog open class="modal">
        <h3>{{ mo.JobType === '2' ? 'ส่งใบเสนอเบี้ย' : 'ส่งใบเสนอราคา' }}</h3>
        <form (ngSubmit)="sendMail(mo)" class="stack">
          <label>ผู้ส่ง <input name="from" [(ngModel)]="mail.From" /></label>
          <label>ผู้รับ <input name="to" [(ngModel)]="mail.To" type="email" /></label>
          <label>เรื่อง <input name="subject" [(ngModel)]="mail.Subject" /></label>
          <label>ข้อความ <textarea name="message" [(ngModel)]="mail.Message" rows="4"></textarea></label>
          <div><button type="submit" [disabled]="sending()">{{ sending() ? 'กำลังส่งข้อมูล' : 'ส่ง' }}</button>
          <button type="button" (click)="mailOrder.set(null)">ยกเลิก</button></div>
        </form>
      </dialog>
    }
  `,
})
export class Order implements OnInit {
  private readonly api = inject(ApiService);
  private readonly dialog = inject(DialogService);
  private readonly session = inject(SessionService);
  private readonly router = inject(Router);

  readonly pageSize = 10;
  readonly page = signal(1);
  readonly total = signal(0);
  readonly rows = signal<OrderRow[]>([]);
  readonly files = signal<{ FileID: number; FilePath: string; Description: string }[]>([]);
  readonly fileOrder = signal<OrderRow | null>(null);
  readonly mailOrder = signal<OrderRow | null>(null);
  readonly sending = signal(false);
  textSearch = '';
  enc = encodeURIComponent;
  mail: MailForm = { From: '', To: '', Cc: '', Subject: '', Message: '' };
  private mailMaster: MailForm | null = null;

  async ngOnInit() {
    const m = await this.api.get<ApiResult<MailForm>>('/CheckCar/Quotation_GetFormMail');
    if (this.session.check(m)) this.mailMaster = m.Data ?? null;
    await this.load();
  }

  search() { this.page.set(1); return this.load(); }
  goPage(p: number) { this.page.set(p); return this.load(); }

  private async load() {
    try {
      const res = await this.api.post<ApiResult<OrderRow[]>>('/Member/Order_GetData',
        { textSearch: this.textSearch, pageSize: this.pageSize, pageNumber: this.page() });
      if (!this.session.check(res)) return;
      this.rows.set(res.Data ?? []);
      this.total.set(res.TotalCount ?? 0);
    } catch { await this.dialog.error('โหลดข้อมูลไม่สำเร็จ'); }
  }

  edit(o: OrderRow) { return this.router.navigateByUrl(`/order-detail/edit/${encodeURIComponent(o.PolOrderKey)}`); }

  async cancel(o: OrderRow) {
    const remark = await this.dialog.prompt('ยืนยันยกเลิกรายการ', '** โปรดระบุเหตุผลในการยกเลิก **');
    if (remark === null) return;
    const res = await this.api.post<ApiResult>('/Member/Order_Cancel', { key: o.PolOrderKey, remark });
    if (!this.session.check(res)) return;
    if (res.Action) { await this.dialog.success(res.Message ?? ''); await this.load(); }
    else await this.dialog.error(res.Message ?? 'ยกเลิกไม่สำเร็จ');
  }

  async issuePolicy(o: OrderRow) {
    if (!(await this.dialog.confirm('ยืนยันรายการ', 'คุณต้องการออกกรมธรรม์ใบคำขอนี้ใช่หรือไม่ ?'))) return;
    const res = await this.api.post<ApiResult & { Url?: string }>('/Member/Order_GetPolicy', { key: o.PolOrderKey });
    if (!this.session.check(res)) return;
    if (res.Action) await this.dialog.success(res.Url ? 'คุณได้ทำการออกกรมธรรม์เรียบร้อยแล้ว' : 'คุณได้ทำรายการเรียบร้อยแล้ว ..\n' + (res.Message ?? ''));
    else await this.dialog.error(res.Message ?? 'ออกกรมธรรม์ไม่สำเร็จ');
    await this.load();
  }

  async openFiles(o: OrderRow) { this.fileOrder.set(o); await this.loadFiles(o); }
  private async loadFiles(o: OrderRow) {
    const res = await this.api.post<ApiResult<{ FileID: number; FilePath: string; Description: string }[]>>('/Member/Order_GetFiles', { key: o.PolOrderKey });
    if (this.session.check(res)) this.files.set(res.Data ?? []);
  }
  async upload(ev: Event, o: OrderRow) {
    const input = ev.target as HTMLInputElement;
    const file = input.files?.[0];
    if (!file) return;
    const fd = new FormData();
    fd.append('key', o.PolOrderKey);
    fd.append('propId', o.PropId);
    fd.append('Filedata', file);
    await this.api.post('/Member/Order_UploadFile', fd);
    input.value = '';
    await this.loadFiles(o);
    await this.load();
  }
  async deleteFile(id: number, o: OrderRow) {
    if (!(await this.dialog.confirm('ยืนยันรายการ', 'คุณต้องการลบไฟล์แนบนี้ใช่หรือไม่ ?'))) return;
    const res = await this.api.post<ApiResult>('/Member/Order_DeleteFile', { key: id });
    if (res.Action) { await this.loadFiles(o); await this.load(); } else await this.dialog.error(res.Message ?? 'ลบไม่สำเร็จ');
  }

  openMail(o: OrderRow) {
    this.mail = { ...(this.mailMaster ?? { From: '', To: '', Cc: '', Subject: '', Message: '' }) };
    if (o.JobType === '2') this.mail.Subject = this.mail.Subject.replace('ข้อเสนอ', 'ใบเสนอเบี้ย');
    this.mailOrder.set(o);
  }
  async sendMail(o: OrderRow) {
    if (!this.mail.To) return void this.dialog.warning('โปรดระบุอีเมล์ผู้รับ');
    if (!isEmail(this.mail.To)) return void this.dialog.warning('โปรดระบุอีเมล์ให้ถูกต้อง');
    if (!this.mail.Subject) return void this.dialog.warning('โปรดระบุชื่อเรื่อง');
    this.sending.set(true);
    try {
      const res = await this.api.post<ApiResult>('/Member/Order_SendMail', {
        id: o.PolOrderKey, jobType: o.JobType, docNo: o.QNumPremium,
        mailFrom: this.mail.From, mailTo: this.mail.To, mailSubject: this.mail.Subject, mailMessage: this.mail.Message,
      });
      if (!this.session.check(res)) return;
      if (res.Action) { this.mailOrder.set(null); await this.dialog.success('คุณได้' + (o.JobType === '2' ? 'ส่งใบเสนอเบี้ย' : 'ส่งใบเสนอราคา') + 'เรียบร้อยแล้ว'); }
      else await this.dialog.error(res.Message ?? 'ส่งไม่สำเร็จ');
    } finally { this.sending.set(false); }
  }
}
