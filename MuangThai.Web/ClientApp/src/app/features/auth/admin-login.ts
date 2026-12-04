import { ChangeDetectionStrategy, Component, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { ApiResult, ApiService } from '../../core/api.service';
import { LegacyPageService } from '../../core/legacy';

/** หน้า "สำหรับผู้ดูแลเว็บไซต์" — โครงเดียวกับ Views/WebAdmin/Login.cshtml เดิม */
@Component({
  selector: 'app-admin-login',
  imports: [FormsModule],
  changeDetection: ChangeDetectionStrategy.Default,
  template: `
    <div class="page-login">
      <section class="error_page_container">
        <div class="container">
          <div class="row">
            <div class="col-lg-5 cancel title_holder">
              <h2>สำหรับผู้ดูแลเว็บไซต์</h2>
              <form (ngSubmit)="formSubmit()" class="form_lg">
                <input type="text" name="u" [(ngModel)]="Username" class="form-control" placeholder="รหัสผู้ใช้งาน" autocomplete="username">
                <input type="password" name="p" [(ngModel)]="Password" class="form-control" placeholder="รหัสผ่าน" autocomplete="current-password">
                <p>&nbsp;</p>
                <button type="submit" class="yello-blue" [disabled]="btnSubmitText !== 'เข้าสู่ระบบ'">
                  <span class="fa fa-unlock-alt" [hidden]="btnSubmitText !== 'เข้าสู่ระบบ'"></span>
                  <span class="glyphicon glyphicon-refresh spinning" [hidden]="btnSubmitText === 'เข้าสู่ระบบ'"></span>
                  {{ btnSubmitText }}&nbsp;&nbsp;
                </button>
              </form>
            </div>
          </div>
        </div>
      </section>
    </div>
  `,
})
export class AdminLogin {
  private readonly api = inject(ApiService);
  private readonly router = inject(Router);
  private readonly page = inject(LegacyPageService);
  Username = ''; Password = ''; btnSubmitText = 'เข้าสู่ระบบ';

  async formSubmit() {
    if (this.Username === '') return void this.page.alertWarning('โปรดระบุรหัสผู้ใช้');
    if (this.Password === '') return void this.page.alertWarning('โปรดระบุรหัสผ่าน');
    this.btnSubmitText = 'กำลังตรวจสอบ';
    try {
      const data = await this.api.post<ApiResult>('/api/auth/admin/login', { username: this.Username, password: this.Password });
      if (data.Action) { await this.api.get('/api/auth/csrf'); await this.router.navigateByUrl('/webadmin/slidehome'); return; }
      this.btnSubmitText = 'เข้าสู่ระบบ';
      void this.page.alertError(data.Message === 'err1' ? 'อีเมล์หรือรหัสผ่านไม่ถูกต้อง' : (data.Message ?? 'เข้าสู่ระบบไม่สำเร็จ'));
    } catch { this.btnSubmitText = 'เข้าสู่ระบบ'; void this.page.alertError('ไม่สามารถเชื่อมต่อเซิร์ฟเวอร์ได้'); }
  }
}
