import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { ApiResult, ApiService } from '../../core/api.service';
import { NoticeService } from '../../core/notice.service';
import { isEmail } from '../../core/validators';

@Component({
  selector: 'app-register',
  imports: [FormsModule, RouterLink],
  template: `
    <h2>สมัครสมาชิก</h2>
    <form (ngSubmit)="submit()">
      <label>ชื่อ-นามสกุล <input name="fullName" [(ngModel)]="fullName" /></label>
      <label>อีเมล์ <input name="email" type="email" [(ngModel)]="email" autocomplete="email" /></label>
      <label>รหัสผ่าน <input name="password" type="password" [(ngModel)]="password" autocomplete="new-password" /></label>
      <label>ยืนยันรหัสผ่าน <input name="confPassword" type="password" [(ngModel)]="confPassword" autocomplete="new-password" /></label>
      <button type="submit" [disabled]="busy()">{{ busy() ? 'กำลังสมัคร' : 'สมัครสมาชิก' }}</button>
    </form>
    <p><a routerLink="/login">มีบัญชีอยู่แล้ว</a></p>
  `,
})
export class Register {
  private readonly api = inject(ApiService);
  private readonly notice = inject(NoticeService);
  private readonly router = inject(Router);

  fullName = '';
  email = '';
  password = '';
  confPassword = '';
  readonly busy = signal(false);

  async submit() {
    if (!this.fullName) return this.notice.warning('โปรดระบุชื่อ-นามสกุล');
    if (!this.email) return this.notice.warning('โปรดระบุอีเมล์');
    if (!isEmail(this.email)) return this.notice.warning('โปรดระบุอีเมล์ให้ถูกต้อง');
    if (!this.password) return this.notice.warning('โปรดระบุรหัสผ่าน');
    if (this.password !== this.confPassword) return this.notice.warning('โปรดระบุยืนยันรหัสผ่านให้ถูกต้อง');
    this.busy.set(true);
    try {
      const res = await this.api.post<ApiResult>('/Member/Register_Submit', {
        fullname: this.fullName, email: this.email, password: this.password,
      });
      if (res.Action) {
        this.notice.success('คุณได้ทำการสมัครสมาชิกเรียบร้อยแล้ว');
        await this.router.navigateByUrl('/login');
      } else {
        this.notice.error(res.Message === 'err1' ? 'อีเมล์นี้ถูกนำมาใช้งานในระบบแล้ว กรุณาเปลี่ยนใหม่' : (res.Message ?? 'สมัครสมาชิกไม่สำเร็จ'));
      }
    } catch {
      this.notice.error('ไม่สามารถเชื่อมต่อเซิร์ฟเวอร์ได้');
    } finally {
      this.busy.set(false);
    }
  }
}
