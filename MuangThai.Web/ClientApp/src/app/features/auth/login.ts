import { ChangeDetectionStrategy, Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { ApiResult, ApiService } from '../../core/api.service';
import { AuthService } from '../../core/auth.service';
import { NoticeService } from '../../core/notice.service';

@Component({
  selector: 'app-login',
  changeDetection: ChangeDetectionStrategy.Default,
  imports: [FormsModule],
  template: `
    <div class="page-memlogin">
      <section class="container-fluid"><div class="container"><div class="row">
        <div class="col-sm-3"></div>
        <div class="col-sm-6">
          <div class="pol-box">
            <form class="form-horizontal" (ngSubmit)="submit()">
              <h3 class="text-blue"><i class="fa fa-users"></i> สมาชิกเข้าสู่ระบบ</h3>
              <hr />
              <div class="form-group">
                <label class="control-label col-sm-3">รหัสผู้ใช้ :</label>
                <div class="col-sm-8"><input name="email" [(ngModel)]="email" type="text" class="form-control" placeholder="Username" autocomplete="username"></div>
              </div>
              <div class="form-group">
                <label class="control-label col-sm-3">รหัสผ่าน :</label>
                <div class="col-sm-8"><input name="password" [(ngModel)]="password" type="password" class="form-control" placeholder="Password" autocomplete="current-password"></div>
              </div>
              <div class="form-group">
                <div class="col-sm-offset-3 col-sm-7">
                  <button type="submit" class="btn btn-success" [disabled]="busy()">
                    @if (busy()) { <span class="glyphicon glyphicon-refresh spinning"></span> } @else { <i class="fa fa-unlock-alt"></i> }
                    {{ busy() ? ' กำลังตรวจสอบ' : ' เข้าสู่ระบบ' }}</button>
                </div>
              </div>
            </form>
            <small class="pull-right">{{ auth.me().Version }}</small>
          </div>
        </div>
        <div class="col-sm-3"></div>
      </div></div></section>
      <p><br /><br /></p>
    </div>
  `,
})
export class Login {
  private readonly api = inject(ApiService);
  private readonly notice = inject(NoticeService);
  private readonly router = inject(Router);
  protected readonly auth = inject(AuthService);

  email = '';
  password = '';
  readonly busy = signal(false);

  async submit() {
    if (!this.email) return this.notice.warning('โปรดระบุรหัสผู้ใช้');
    if (!this.password) return this.notice.warning('โปรดระบุรหัสผ่าน');
    this.busy.set(true);
    try {
      const res = await this.api.post<ApiResult>('/api/auth/login', { email: this.email, password: this.password });
      if (res.Action) { await this.api.get('/api/auth/csrf'); await this.router.navigateByUrl('/'); }
      else this.notice.error(res.Message ?? 'เข้าสู่ระบบไม่สำเร็จ');
    } catch {
      this.notice.error('ไม่สามารถเชื่อมต่อเซิร์ฟเวอร์ได้');
    } finally {
      this.busy.set(false);
    }
  }
}
