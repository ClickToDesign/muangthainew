import { ChangeDetectionStrategy, Component, inject, OnInit, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ApiResult, ApiService } from '../../core/api.service';
import { DialogService } from '../../core/dialog.service';
import { SessionService } from '../../core/session.service';
import { isEmail } from '../../core/validators';

@Component({
  selector: 'app-profile',
  changeDetection: ChangeDetectionStrategy.Default,
  imports: [FormsModule],
  template: `
    <div class="page-memlogin">
      <section class="container-fluid"><div class="container"><div class="row">
        <div class="col-sm-3"></div>
        <div class="col-sm-6">
          <div class="pol-box">
            <form class="form-horizontal" (ngSubmit)="submit()">
              <h3 class="text-blue"><i class="fa fa-key"></i> ข้อมูลผู้ใช้งาน</h3>
              <hr />
              <div class="form-group">
                <label class="control-label col-sm-4"><span class="text-danger">*</span> ชื่อ-นามสกุล :</label>
                <div class="col-sm-7"><input name="fullName" [(ngModel)]="f.fullName" type="text" disabled class="form-control"></div>
              </div>
              <div class="form-group">
                <label class="control-label col-sm-4"><span class="text-danger">*</span> อีเมล์ :</label>
                <div class="col-sm-7"><input name="email" [(ngModel)]="f.email" type="text" disabled class="form-control"></div>
              </div>
              <div class="form-group">
                <label class="control-label col-sm-4">รหัสผู้ใช้เดิม :</label>
                <div class="col-sm-7"><input name="oldUser" [value]="oldUser" type="text" disabled class="form-control"></div>
              </div>
            </form>
          </div>
        </div>
        <div class="col-sm-3"></div>
      </div></div></section>
      <p><br /><br /></p>
    </div>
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
