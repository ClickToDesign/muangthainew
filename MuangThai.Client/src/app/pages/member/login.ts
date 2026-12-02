import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { ApiResult, ApiService } from '../../core/api.service';
import { NoticeService } from '../../core/notice.service';

@Component({
  selector: 'app-login',
  imports: [FormsModule, RouterLink],
  template: `
    <h2>เข้าสู่ระบบ</h2>
    <form (ngSubmit)="submit()">
      <label>รหัสผู้ใช้ <input name="email" [(ngModel)]="email" autocomplete="username" /></label>
      <label>รหัสผ่าน <input name="password" type="password" [(ngModel)]="password" autocomplete="current-password" /></label>
      <button type="submit" [disabled]="busy()">{{ busy() ? 'กำลังตรวจสอบ' : 'เข้าสู่ระบบ' }}</button>
    </form>
    <p><a routerLink="/forget">ลืมรหัสผ่าน</a> · <a routerLink="/register">สมัครสมาชิก</a></p>
  `,
})
export class Login {
  private readonly api = inject(ApiService);
  private readonly notice = inject(NoticeService);
  private readonly router = inject(Router);

  email = '';
  password = '';
  readonly busy = signal(false);

  async submit() {
    if (!this.email) return this.notice.warning('โปรดระบุรหัสผู้ใช้');
    if (!this.password) return this.notice.warning('โปรดระบุรหัสผ่าน');
    this.busy.set(true);
    try {
      const res = await this.api.post<ApiResult>('/Member/Login_Submit', { email: this.email, password: this.password });
      if (res.Action) await this.router.navigateByUrl('/');
      else this.notice.error(res.Message ?? 'เข้าสู่ระบบไม่สำเร็จ');
    } catch {
      this.notice.error('ไม่สามารถเชื่อมต่อเซิร์ฟเวอร์ได้');
    } finally {
      this.busy.set(false);
    }
  }
}
