import { Component, inject, OnInit, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ApiResult, ApiService } from '../../core/api.service';
import { DialogService } from '../../core/dialog.service';
import { SessionService } from '../../core/session.service';
import { isEmail } from '../../core/validators';

@Component({
  selector: 'app-profile',
  imports: [FormsModule],
  template: `
    <h2>ข้อมูลส่วนตัว</h2>
    <form (ngSubmit)="submit()" class="stack">
      <label>ชื่อ-นามสกุล <input name="fullName" [(ngModel)]="f.fullName" /></label>
      <label>อีเมล์ <input name="email" type="email" [(ngModel)]="f.email" /></label>
      <label>รหัสผู้ใช้เดิม <input name="oldUser" [value]="oldUser" disabled /></label>
      <label>รหัสผ่านเดิม <input name="oldPassw" type="password" [(ngModel)]="f.oldPassw" autocomplete="current-password" /></label>
      <label>รหัสผู้ใช้ใหม่ <input name="newUser" [(ngModel)]="f.newUser" /></label>
      <label>รหัสผ่านใหม่ <input name="newPassw" type="password" [(ngModel)]="f.newPassw" autocomplete="new-password" /></label>
      <button type="submit" [disabled]="busy()">{{ busy() ? 'กำลังบันทึก' : 'บันทึกข้อมูล' }}</button>
    </form>
  `,
})
export class Profile implements OnInit {
  private readonly api = inject(ApiService);
  private readonly dialog = inject(DialogService);
  private readonly session = inject(SessionService);

  readonly busy = signal(false);
  oldUser = '';
  f = { fullName: '', email: '', oldPassw: '', newUser: '', newPassw: '' };

  async ngOnInit() {
    const res = await this.api.get<ApiResult<{ FullName: string; Email: string; UserName: string }>>('/Member/EditProfile_GetData');
    if (!this.session.check(res) || !res.Data) return;
    this.f.fullName = res.Data.FullName;
    this.f.email = res.Data.Email;
    this.oldUser = res.Data.UserName;
  }

  async submit() {
    if (!this.f.fullName) return void this.dialog.warning('โปรดระบุชื่อ-นามสกุล');
    if (!this.f.email) return void this.dialog.warning('โปรดระบุอีเมล์');
    if (!isEmail(this.f.email)) return void this.dialog.warning('โปรดระบุอีเมล์ให้ถูกต้อง');
    if (!this.f.oldPassw) return void this.dialog.warning('โปรดระบุยืนยันรหัสผ่านเดิม');
    this.busy.set(true);
    try {
      const res = await this.api.post<ApiResult>('/Member/EditProfile_Submit', this.f);
      if (!this.session.check(res)) return;
      if (res.Action) {
        if (this.f.newUser) this.oldUser = this.f.newUser;
        this.f.oldPassw = this.f.newUser = this.f.newPassw = '';
        await this.dialog.success('บันทึกข้อมูลเรียบร้อยแล้ว');
      } else await this.dialog.error(res.Message ?? 'บันทึกไม่สำเร็จ');
    } finally { this.busy.set(false); }
  }
}
