import { ChangeDetectionStrategy, Component, inject, OnInit, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { DomSanitizer, SafeResourceUrl } from '@angular/platform-browser';
import { RouterLink } from '@angular/router';
import { AuthService } from '../../core/auth.service';
import { LegacyPageService } from '../../core/legacy';
import { ApiResult, ApiService } from '../../core/api.service';
import { DialogService } from '../../core/dialog.service';
import { isEmail } from '../../core/validators';

interface ContactInfo {
  CompName: string; Address_1: string; Address_2: string; Telephone: string; Email: string; OfficeTime_1: string; OfficeTime_2: string;
  Latitude: string; Longitude: string;
}

@Component({
  selector: 'app-contact',
  imports: [FormsModule, RouterLink],
  changeDetection: ChangeDetectionStrategy.Default,
  template: `
    <div class="page_contact">
      <section class="p0 container-fluid banner about_banner" style="background: url('/FileResource/Contact/bg_contact.jpg') no-repeat center">
        <div class="about_banner_opacity"><div class="container"><div class="banner_info_about">
          <h1>ติดต่อเรา</h1>
          <ul>
            <li><a routerLink="/">หน้าหลัก</a></li>
            <li><i class="fa fa-angle-right"></i></li>
            <li>ติดต่อเรา</li>
          </ul>
        </div></div></div>
      </section>
      <section class="container">
        <div class="row">
          @if (info(); as c) {
            <div class="col-md-6">
              @if (auth.me().IsAdmin) {
                <a (click)="btnEditClick()" href="javascript:;" class="red">แก้ไขข้อมูล <i class="fa fa-edit"></i></a>
                <p>&nbsp;</p>
              }
              <section class="advisor_name">
                <div class="advisor_contact_info">
                  <h4>{{ c.CompName }}</h4>
                  <p>{{ c.Address_1 }} {{ c.Address_2 }}</p>
                  <ul>
                    <li><i class="fa fa-phone"></i> {{ c.Telephone }}</li>
                    <li><i class="fa fa-envelope-o"></i><a [href]="'mailto:' + c.Email">{{ c.Email }}</a></li>
                  </ul>
                </div>
              </section>
              <section class="contact_us_container">
                <div class="form_holder">
                  <form class="contact-form" (ngSubmit)="send()">
                    <input name="name" [(ngModel)]="f.name" class="form-control" type="text" placeholder="ชื่อ-นามสกุล">
                    <input name="email" [(ngModel)]="f.email" class="form-control" type="email" placeholder="อีเมล์">
                    <input name="subject" [(ngModel)]="f.subject" class="form-control" type="text" placeholder="ชื่อเรื่อง">
                    <textarea name="message" [(ngModel)]="f.message" placeholder="ข้อความ"></textarea>
                    <button type="submit" class="submit" [disabled]="busy()"><strong>{{ busy() ? 'กำลังส่งข้อความ' : 'ส่งข้อความ' }}</strong> <i class="fa fa-arrow-circle-right"></i></button>
                  </form>
                </div>
                <p></p>
              </section>
            </div>
            <div class="col-md-6">
              <div class="map"><div class="google-map" id="contact-google-map">
                @if (mapUrl(); as m) { <iframe [src]="m" width="100%" height="100%" style="border:0" loading="lazy" referrerpolicy="no-referrer-when-downgrade" title="แผนที่"></iframe> }
              </div></div>
            </div>
          }
        </div>
      </section>
      @if (auth.me().IsAdmin) {
        <div id="modalContact" class="modal fade bs-example-modal-lg" [class.in]="showModal" [style.display]="showModal ? 'block' : 'none'" tabindex="-1" role="dialog">
          <div class="modal-dialog modal-lg" role="document"><div class="modal-content">
            <div class="modal-header">
              <button type="button" class="close" (click)="showModal = false" aria-label="Close"><span aria-hidden="true">&times;</span></button>
              <h4 class="modal-title">รายละเอียดข้อมูลติดต่อบริษัทฯ</h4>
            </div>
            <div class="modal-body">
              <div class="form-horizontal">
                <h3 class="text-blue">ข้อมูลบริษัทฯ</h3>
                <div class="form-group"><h4 class="col-sm-3">ชื่อบริษัท :</h4><div class="col-sm-9"><input [(ngModel)]="form.CompName" name="CompName" type="text" class="form-control" /></div></div>
                <div class="form-group"><h4 class="col-sm-3">ที่อยู่ 1 :</h4><div class="col-sm-9"><input [(ngModel)]="form.Address_1" name="Address_1" type="text" class="form-control" /></div></div>
                <div class="form-group"><h4 class="col-sm-3">ที่อยู่ 2 :</h4><div class="col-sm-9"><input [(ngModel)]="form.Address_2" name="Address_2" type="text" class="form-control" /></div></div>
                <div class="form-group"><h4 class="col-sm-3">โทรศัพท์ :</h4><div class="col-sm-9"><input [(ngModel)]="form.Telephone" name="Telephone" type="text" class="form-control" /></div></div>
                <div class="form-group"><h4 class="col-sm-3">อีเมล์ :</h4><div class="col-sm-9"><input [(ngModel)]="form.Email" name="Email" type="text" class="form-control" /></div></div>
                <div class="form-group"><h4 class="col-sm-3">วันเวลาทำการ 1 :</h4><div class="col-sm-9"><input [(ngModel)]="form.OfficeTime_1" name="OfficeTime_1" type="text" class="form-control" /></div></div>
                <div class="form-group"><h4 class="col-sm-3">วันเวลาทำการ 2 :</h4><div class="col-sm-9"><input [(ngModel)]="form.OfficeTime_2" name="OfficeTime_2" type="text" class="form-control" /></div></div>
                <hr />
                <h3 class="text-blue">ข้อมูลแผนที่ :</h3>
                <div class="form-group"><h4 class="col-sm-3">ละติจูด :</h4><div class="col-sm-9"><input [(ngModel)]="form.Latitude" name="Latitude" type="text" class="form-control" /></div></div>
                <div class="form-group"><h4 class="col-sm-3">ลองจิจูด :</h4><div class="col-sm-9"><input [(ngModel)]="form.Longitude" name="Longitude" type="text" class="form-control" /></div></div>
                <div class="form-group"><div class="col-sm-offset-3 col-sm-9">
                  <a class="btn btn-info btn-sm" target="_blank" rel="noopener" [href]="'https://www.google.com/maps/search/' + encodeUri((form.Address_1 || '') + ' ' + (form.Address_2 || ''))"><i class="fa fa-search"></i> ค้นหาพิกัด</a>
                </div></div>
              </div>
            </div>
            <div class="modal-footer">
              <button (click)="btnModalSubmitClick()" type="button" class="btn btn-success" [disabled]="btnModalSubmitText !== 'บันทึก'">
                <i class="glyphicon glyphicon-floppy-saved" [hidden]="btnModalSubmitText !== 'บันทึก'"></i><i class="glyphicon glyphicon-refresh spinning" [hidden]="btnModalSubmitText === 'บันทึก'"></i>&nbsp;{{ btnModalSubmitText }}
              </button>
              <button type="button" class="btn btn-danger" (click)="showModal = false"><i class="glyphicon glyphicon-floppy-remove"></i>&nbsp;ยกเลิก</button>
            </div>
          </div></div>
        </div>
      }
    </div>
  `,
})
export class Contact implements OnInit {
  private readonly api = inject(ApiService);
  private readonly dialog = inject(DialogService);
  readonly info = signal<ContactInfo | null>(null);
  readonly busy = signal(false);
  protected readonly auth = inject(AuthService);
  private readonly pageSvc = inject(LegacyPageService);
  showModal = false; form: any = {}; btnModalSubmitText = 'บันทึก'; encodeUri = encodeURIComponent;
  btnEditClick() { this.form = { ...(this.info() as any) }; this.showModal = true; }
  async btnModalSubmitClick() {
    this.btnModalSubmitText = 'กำลังบันทึก';
    try {
      const res = await this.api.post<ApiResult>('/Home/Contact_Submit', { model: this.form });
      this.btnModalSubmitText = 'บันทึก';
      if (res.Action) { this.showModal = false; void this.pageSvc.alertSuccess('คุณได้ทำการบันทึกรายการเรียบร้อยแล้ว'); await this.ngOnInit(); }
      else void this.pageSvc.alertError(res.Message ?? 'บันทึกไม่สำเร็จ');
    } catch { this.btnModalSubmitText = 'บันทึก'; void this.pageSvc.alertError('บันทึกไม่สำเร็จ'); }
  }
  private readonly san = inject(DomSanitizer);
  readonly mapUrl = signal<SafeResourceUrl | null>(null);
  f = { name: '', email: '', subject: '', message: '' };

  async ngOnInit() {
    const c = await this.api.get<ContactInfo>('/Home/Contact_GetData');
    this.info.set(c);
    if (c.Latitude && c.Longitude && /^-?[0-9.]+$/.test(c.Latitude) && /^-?[0-9.]+$/.test(c.Longitude))
      this.mapUrl.set(this.san.bypassSecurityTrustResourceUrl(`https://maps.google.com/maps?q=${c.Latitude},${c.Longitude}&z=16&output=embed`));
  }

  async send() {
    if (!this.f.name) return void this.dialog.warning('โปรดระบุชื่อ-นามสกุล');
    if (!this.f.email) return void this.dialog.warning('โปรดระบุอีเมล์');
    if (!isEmail(this.f.email)) return void this.dialog.warning('โปรดระบุอีเมล์ให้ถูกต้อง');
    if (!this.f.subject) return void this.dialog.warning('โปรดระบุชื่อเรื่อง');
    if (!this.f.message) return void this.dialog.warning('โปรดระบุข้อความ');
    this.busy.set(true);
    try {
      const res = await this.api.post<ApiResult>('/Home/Contact_SendForm', this.f);
      if (res.Action) { this.f = { name: '', email: '', subject: '', message: '' }; await this.dialog.success('คุณได้ทำการส่งข้อความเรียบร้อยแล้ว'); }
      else await this.dialog.error(res.Message ?? 'ไม่สามารถส่งข้อความได้ในขณะนี้');
    } finally { this.busy.set(false); }
  }
}
