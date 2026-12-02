import { Component, inject, OnInit, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ApiResult, ApiService } from '../../core/api.service';
import { DialogService } from '../../core/dialog.service';
import { isEmail } from '../../core/validators';

interface ContactInfo {
  CompName: string; Address_1: string; Address_2: string; Telephone: string; Email: string; OfficeTime_1: string; OfficeTime_2: string;
  Latitude: string; Longitude: string;
}

@Component({
  selector: 'app-contact',
  imports: [FormsModule],
  template: `
    <h2>ติดต่อเรา</h2>
    @if (info(); as c) {
      <address>
        <strong>{{ c.CompName }}</strong><br />{{ c.Address_1 }}<br />{{ c.Address_2 }}<br />{{ c.Telephone }}<br />{{ c.Email }}<br />
        {{ c.OfficeTime_1 }}<br />{{ c.OfficeTime_2 }}
      </address>
      <p><a [href]="'https://www.google.com/maps?q=' + c.Latitude + ',' + c.Longitude" target="_blank" rel="noopener">เปิดแผนที่</a></p>
    }
    <form (ngSubmit)="send()" class="stack">
      <label>ชื่อ <input name="name" [(ngModel)]="f.name" /></label>
      <label>อีเมล์ <input name="email" type="email" [(ngModel)]="f.email" /></label>
      <label>หัวข้อ <input name="subject" [(ngModel)]="f.subject" /></label>
      <label>ข้อความ <textarea name="message" rows="4" [(ngModel)]="f.message"></textarea></label>
      <button type="submit" [disabled]="busy()">{{ busy() ? 'กำลังส่งข้อความ' : 'ส่งข้อความ' }}</button>
    </form>
  `,
})
export class Contact implements OnInit {
  private readonly api = inject(ApiService);
  private readonly dialog = inject(DialogService);
  readonly info = signal<ContactInfo | null>(null);
  readonly busy = signal(false);
  f = { name: '', email: '', subject: '', message: '' };

  async ngOnInit() { this.info.set(await this.api.get<ContactInfo>('/Home/Contact_GetData')); }

  async send() {
    if (!this.f.name) return void this.dialog.warning('โปรดระบุชื่อ');
    if (!this.f.email) return void this.dialog.warning('โปรดระบุอีเมล์');
    if (!isEmail(this.f.email)) return void this.dialog.warning('โปรดระบุอีเมล์ให้ถูกต้อง');
    if (!this.f.message) return void this.dialog.warning('โปรดระบุข้อความ');
    this.busy.set(true);
    try {
      const res = await this.api.post<ApiResult>('/Home/Contact_SendForm', this.f);
      if (res.Action) { this.f = { name: '', email: '', subject: '', message: '' }; await this.dialog.success('ส่งข้อความเรียบร้อยแล้ว'); }
      else await this.dialog.error(res.Message ?? 'ส่งข้อความไม่สำเร็จ');
    } finally { this.busy.set(false); }
  }
}
