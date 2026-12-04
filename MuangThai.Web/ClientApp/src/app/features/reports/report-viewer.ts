import { ChangeDetectionStrategy, Component, inject, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute } from '@angular/router';
import { DxReportViewerModule } from 'devexpress-reporting-angular';
import { ApiService } from '../../core/api.service';
import { LegacyPageService } from '../../core/legacy';

/**
 * แสดงรายงานด้วย DevExpress Document Viewer (Preview / Print / Export) — ตรวจสิทธิ์ที่ฝั่ง server (MtiReportResolver)
 * เส้นทาง: /report-viewer/:kind/:id  โดย kind = application | policy-order | quotation
 * ใบเสนอราคา: มีปุ่ม "คลิ๊กเพื่อทำการส่งอีเมล์" และแบบฟอร์มส่งใบเสนอราคา เหมือน Reports/Quotation.aspx (controller ReportQuotation) เดิม
 */
@Component({
  selector: 'app-report-viewer',
  changeDetection: ChangeDetectionStrategy.Default,
  imports: [DxReportViewerModule, FormsModule],
  template: `
    @if (kind === 'quotation') {
      <div class="well">
        <p class="text-center">
          <a (click)="btnOpenMail()" href="javascript:;" class="btn btn-info btn-lg"><i class="fa fa-send"></i>&nbsp;คลิ๊กเพื่อทำการส่งอีเมล์</a>
        </p>
        <div class="modal fade" id="sendMailModal" [class.in]="showMail" [style.display]="showMail ? 'block' : 'none'" tabindex="-1" role="dialog">
          <div class="modal-dialog" role="document">
            <div class="modal-content">
              <div class="modal-header">
                <h3 class="modal-title">แบบฟอร์มส่งใบเสนอราคา</h3>
                <button type="button" class="close" (click)="closeMail()" aria-label="Close"><span aria-hidden="true">&times;</span></button>
              </div>
              <div class="modal-body">
                <div class="well well-sm form-horizontal">
                  <div class="form-group form-sm">
                    <label class="col-sm-2 control-label">ส่งจาก :</label>
                    <div class="col-sm-10"><input [(ngModel)]="Send.From" name="from" type="text" disabled class="form-control"></div>
                  </div>
                  <div class="form-group form-sm">
                    <label class="col-sm-2 control-label">ถึง :</label>
                    <div class="col-sm-10"><input [(ngModel)]="Send.To" name="to" type="text" disabled class="form-control"></div>
                  </div>
                  <div class="form-group form-sm">
                    <label class="col-sm-2 control-label">ชื่อเรื่อง:</label>
                    <div class="col-sm-10"><input [(ngModel)]="Send.Subject" name="subject" type="text" class="form-control"></div>
                  </div>
                  <div class="form-group form-sm">
                    <label class="col-sm-2 control-label">ข้อความ:</label>
                    <div class="col-sm-10"><textarea [(ngModel)]="Send.Message" name="message" class="form-control"></textarea></div>
                  </div>
                </div>
              </div>
              <div class="modal-footer">
                <button type="button" (click)="btnSubmit()" [disabled]="btnSubmitText !== 'ส่งใบเสนอราคา'" class="btn btn-info">
                  @if (btnSubmitText === 'ส่งใบเสนอราคา') { <i class="fa fa-send"></i> } @else { <span class="glyphicon glyphicon-refresh spinning"></span> }&nbsp;{{ btnSubmitText }}
                </button>
                <button type="button" class="btn btn-secondary" (click)="closeMail()" [disabled]="btnSubmitText !== 'ส่งใบเสนอราคา'"><i class="fa fa-close"></i>&nbsp;ยกเลิก</button>
              </div>
            </div>
          </div>
        </div>
        @if (showMail) { <div class="modal-backdrop fade in"></div> }
      </div>
    }
    <dx-report-viewer [reportUrl]="reportUrl" height="100vh">
      <dxrv-request-options [invokeAction]="invokeAction" [host]="host"></dxrv-request-options>
    </dx-report-viewer>`,
})
export class ReportViewer implements OnInit {
  constructor() {
    // โหลด CSS ของ DevExtreme/Document Viewer เฉพาะหน้านี้ (ไม่ให้บวม bundle หลัก)
    if (!document.getElementById('dx-viewer-css')) {
      const l = document.createElement('link');
      l.id = 'dx-viewer-css'; l.rel = 'stylesheet'; l.href = '/dx-viewer.css';
      document.head.appendChild(l);
    }
  }
  private readonly route = inject(ActivatedRoute);
  private readonly api = inject(ApiService);
  private readonly pageService = inject(LegacyPageService);
  protected readonly host = location.origin;
  protected readonly invokeAction = '/api/reporting/viewer';
  protected readonly kind = this.route.snapshot.paramMap.get('kind') ?? '';
  private readonly id = this.route.snapshot.paramMap.get('id') ?? '';
  protected readonly reportUrl = `${this.kind}:${this.id}`;

  showMail = false;
  btnSubmitText = 'ส่งใบเสนอราคา';
  Send: any = {};
  private SendMaster: any = {};
  private head: any = {};

  async ngOnInit() {
    if (this.kind !== 'quotation') return;
    const res: any = await this.api.get('/CheckCar/Quotation_GetFormMail');
    if (res?.InSession) this.SendMaster = { ...res.Data };
    const h: any = await this.api.get('/CheckCar/Quotation_GetHead', { quotationNo: this.id });
    this.head = h?.Data ?? {};
  }

  btnOpenMail() { this.Send = { ...this.SendMaster }; this.showMail = true; document.body.classList.add('modal-open'); }
  closeMail() { this.showMail = false; document.body.classList.remove('modal-open'); }

  async btnSubmit() {
    if (!this.Send.To) return void this.pageService.alertWarning('โปรดระบุอีเมล์ผู้รับ');
    if (!this.pageService.isEmail(this.Send.To)) return void this.pageService.alertWarning('โปรดระบุอีเมล์ให้ถูกต้อง');
    if (!this.Send.Subject) return void this.pageService.alertWarning('โปรดระบุชื่อเรื่อง');
    this.btnSubmitText = 'กำลังส่ง';
    try {
      const res: any = await this.api.post('/CheckCar/Quotation_SendMail', {
        mailFrom: this.Send.From, mailTo: this.Send.To, mailSubject: this.Send.Subject, mailMessage: this.Send.Message ?? '',
        quotationNo: this.id, carBrand: this.head.CarBrand ?? '', carBrandName: this.head.CarBrandName ?? '',
        carModel: this.head.CarModel ?? '', carModelName: this.head.CarModelName ?? '', carYear: this.head.CarYear ?? '',
      });
      this.btnSubmitText = 'ส่งใบเสนอราคา';
      if (res?.Action) { this.Send = { ...this.SendMaster }; this.closeMail(); void this.pageService.alertSendSuccess('คุณได้ส่งใบเสนอราคาเรียบร้อยแล้ว'); }
      else void this.pageService.alertError(res?.Message ?? 'ส่งใบเสนอราคาไม่สำเร็จ');
    } catch { this.btnSubmitText = 'ส่งใบเสนอราคา'; void this.pageService.alertError('ส่งใบเสนอราคาไม่สำเร็จ'); }
  }
}
