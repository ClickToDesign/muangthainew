import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { ApiResult, ApiService } from '../../core/api.service';
import { NoticeService } from '../../core/notice.service';
import { isEmail } from '../../core/validators';

@Component({
  selector: 'app-forget',
  imports: [FormsModule, RouterLink],
  template: `
    <h2>ลืมรหัสผ่าน</h2>
    <form (ngSubmit)="submit()">
      <label>อีเมล์ <input name="email" type="email" [(ngModel)]="email" autocomplete="email" /></label>
      <button type="submit" [disabled]="busy()">{{ busy() ? 'กำลังส่งรหัสผ่าน' : 'ส่งรหัสผ่าน' }}</button>
    </form>
    <p><a routerLink="/login">กลับไปเข้าสู่ระบบ</a></p>
  `,
})
export class Forget {
  private readonly api = inject(ApiService);
  private readonly notice = inject(NoticeService);
  private readonly router = inject(Router);

  email = '';
  readonly busy = signal(false);

  async submit() {
    if (!this.email) return this.notice.warning('โปรดระบุอีเมล์');
    if (!isEmail(this.email)) return this.notice.warning('โปรดระบุอีเมล์ให้ถูกต้อง');
    this.busy.set(true);
    try {
      const res = await this.api.post<ApiResult>('/Member/Forget_Submit', { email: this.email });
      if (res.Action) {
        this.notice.success('ระบบได้ทำการส่งรหัสผ่านไปทางอีเมล์เรียบร้อยแล้ว');
        await this.router.navigateByUrl('/login');
      } else {
        this.notice.error(res.Message === 'err1' ? 'ไม่มีอีเมล์นี้อยู่ในระบบ กรุณาตรวจสอบใหม่อีกครั้ง' : (res.Message ?? 'ส่งรหัสผ่านไม่สำเร็จ'));
      }
    } catch {
      this.notice.error('ไม่สามารถเชื่อมต่อเซิร์ฟเวอร์ได้');
    } finally {
      this.busy.set(false);
    }
  }
}
