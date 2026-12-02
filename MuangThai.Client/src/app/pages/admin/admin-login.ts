import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { ApiResult, ApiService } from '../../core/api.service';
import { DialogService } from '../../core/dialog.service';

@Component({
  selector: 'app-admin-login',
  imports: [FormsModule],
  template: `
    <h2>เข้าสู่ระบบผู้ดูแลเว็บไซต์</h2>
    <form (ngSubmit)="submit()" class="stack">
      <label>ชื่อผู้ใช้ <input name="u" [(ngModel)]="username" autocomplete="username" /></label>
      <label>รหัสผ่าน <input name="p" type="password" [(ngModel)]="password" autocomplete="current-password" /></label>
      <button type="submit" [disabled]="busy()">{{ busy() ? 'กำลังตรวจสอบ' : 'เข้าสู่ระบบ' }}</button>
    </form>
  `,
})
export class AdminLogin {
  private readonly api = inject(ApiService);
  private readonly dialog = inject(DialogService);
  private readonly router = inject(Router);
  username = ''; password = '';
  readonly busy = signal(false);

  async submit() {
    if (!this.username) return void this.dialog.warning('โปรดระบุชื่อผู้ใช้');
    if (!this.password) return void this.dialog.warning('โปรดระบุรหัสผ่าน');
    this.busy.set(true);
    try {
      const res = await this.api.post<ApiResult>('/WebAdmin/Login_Submit', { username: this.username, password: this.password });
      if (res.Action) await this.router.navigateByUrl('/admin');
      else await this.dialog.error(res.Message ?? 'เข้าสู่ระบบไม่สำเร็จ');
    } finally { this.busy.set(false); }
  }
}
