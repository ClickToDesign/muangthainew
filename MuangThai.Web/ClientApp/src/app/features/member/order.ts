// @ts-nocheck
/* สร้างจาก Content/js/app.js (controller MemOrder) และ Views/Member/Order.cshtml */
import { CommonModule } from '@angular/common';
import { ChangeDetectionStrategy, Component, inject, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { DxTemplateModule } from 'devextreme-angular/core';
import { DxDataGridModule } from 'devextreme-angular/ui/data-grid';
import { ensureDxStyles } from '../../core/dx-styles';
import { LegacyHttp, LegacyPageService } from '../../core/legacy';
import { MemPage } from '../../shared/mem-page';
import { Pager } from '../../shared/pager';

/** หน้า "รายการข้อมูลใบคำขอ" — โครง ตาราง และหน้าต่างย่อย เหมือน Views/Member/Order.cshtml เดิม */
@Component({
  selector: 'app-order',
  imports: [CommonModule, FormsModule, RouterLink, DxDataGridModule, DxTemplateModule, MemPage, Pager],
  templateUrl: './order.html',
  changeDetection: ChangeDetectionStrategy.Default,
})
export class Order implements OnInit {
  [key: string]: any;
  readonly $http = inject(LegacyHttp);
  readonly pageService = inject(LegacyPageService);
  private readonly router = inject(Router);
  enc = encodeURIComponent;
  OrderList: any[] = []; totalItems = 0; DetailList: any[] = []; Mail: any = {}; MailMaster: any = {};

  ngOnInit() { ensureDxStyles(); this.init(); }
  copy(x: any) { return JSON.parse(JSON.stringify(x)); }

  /** แทน jQuery ($) เท่าที่ controller เดิมใช้: .val() .modal('show'|'hide') */
  $j(sel: string): any {
    const el = () => document.querySelector(sel) as HTMLElement | null;
    const stub: any = {
      length: 0, val: () => (el() as any)?.value ?? '', css: () => stub, data: () => ({ settings: {} }), uploadifive: () => stub,
      modal: (cmd: string) => {
        const m = el(); if (!m) return stub;
        if (cmd === 'show') { m.style.display = 'block'; m.classList.add('in'); document.body.classList.add('modal-open'); }
        else { m.style.display = 'none'; m.classList.remove('in'); document.body.classList.remove('modal-open'); }
        return stub;
      },
    };
    return stub;
  }
  closeModal(ev: Event) {
    const m = (ev.target as HTMLElement).closest('.modal') as HTMLElement | null;
    if (m) { m.style.display = 'none'; m.classList.remove('in'); document.body.classList.remove('modal-open'); }
  }

  init() {
this.fileKey = '';
this.FileList = [];
this.itemsPage = 10;
this.currentPage = 1;
this.textSearch = '';
this.btnMailSubmitText = 'ส่งใบเสนอเบี้ย';
this.$http.get("../CheckCar/Quotation_GetFormMail").success((res) => {
    if (this.pageService.checkInSession(res)) {
        this.MailMaster = this.copy(res.Data);
    }
});
this.getGridData();

  }

  isNumber(val) {

    return !isNaN(parseFloat(val.replace(',', '')));

  }

  getGridData() {

    this.$http.call({
        method: "post",
        url: "Member/Order_GetData",
        data: { textSearch: this.textSearch, pageSize: this.itemsPage, pageNumber: this.currentPage }
    }).success((res) => {
        this.pageService.checkInSession(res);
        this.OrderList = res.Data;
        this.totalItems = res.TotalCount;
    }).error((res, status) => {
        this.pageService.alertError(status);
    });

  }

  btnViewClick(id) {

    this.DetailList = [];
    this.$j('#modalView').modal('show');
    this.$http.get("Member/Order_GetDetail?packid=" + encodeURIComponent(id))
        .success((data) => {
            this.DetailList = data;
        }).error((data, status) => { });

  }

  btnEditOrder(id) {

    this.router.navigateByUrl('/order-detail/edit/' + encodeURIComponent(id));

  }

  btnDeleteOrder(id) {

    let html = '<div class="row">' +
        '<div class="col-sm-1"></div><div class="col-sm-10 text-danger"><p>** โปรดระบุเหตุผลในการยกเลิก **</P><textarea id="orderCancelRemark" class="form-control"></textarea></div><div class="col-sm-1"></div>' +
        '</div>';
    this.pageService.confirmHTML('ยืนยันยกเลิกรายการ', html, (isConfirmed) => {
        if (isConfirmed) {
            let remark = this.$j('#orderCancelRemark').val();
            if (remark !== '' && remark !== null) {
                this.$j('#modalCancelOrder').modal('show');
                this.$http.call({
                    method: "post",
                    url: "Member/Order_Cancel",
                    data: { key: id, remark: remark }
                }).success((data) => {
                    if (this.pageService.checkInSession(data)) {
                        if (data.Action) {
                            this.getGridData();
                            this.$j('#modalCancelOrder').modal('hide');
                            this.pageService.alertSendSuccess(data.Message);
                        }
                        else {
                            this.$j('#modalCancelOrder').modal('hide');
                            this.pageService.alertError(data.Message);
                        }
                    }
                }).error((data, status) => { });
            }
            else {
                this.btnDeleteOrder(id);
            }
        }
    });

  }

  btnAddPolicy(id) {

    this.pageService.confirm('ยืนยันรายการ', 'คุณต้องการออกกรมธรรม์ใบคำขอนี้ใช่หรือไม่ ?', (isConfirmed) => {
        if (isConfirmed) {
            this.$j('#modalSendPolicy').modal('show');
            this.$http.call({
                method: "post",
                url: "Member/Order_GetPolicy",
                data: { key: id }
            }).success((res) => {
                if (this.pageService.checkInSession(res)) {
                    this.$j('#modalSendPolicy').modal('hide');
                    if (res.Action) {
                        if (res.Url !== '') {
                            this.pageService.alertSendSuccess('คุณได้ทำการออกกรมธรรม์เรียบร้อยแล้ว');
                        }
                        else {
                            this.pageService.alertSendSuccess('คุณได้ทำรายการเรียบร้อยแล้ว ..\n' + res.Message);
                        }
                    }
                    else {
                        this.pageService.alertError(res.Message);
                    }
                }
            }).error((res, status) => { });
        }
    });

  }

  btnUploadFileClick(id, propId) {

    this.fileKey = id;
    this.FileList = [];
    this.$j('#modalUpload').modal('show');
    this.getFileUpload();

  }

  setUploadFileComplete() {

    this.getFileUpload(this.fileKey);

  }

  btnDownloadClick(name, url) {

    window.open('/' + url, '_blank');

  }

  btnFileDeleteClick(id) {

    this.pageService.confirm('ยืนยันรายการ', 'คุณต้องการลบไฟล์แนบนี้ใช่หรือไม่ ?', (isConfirmed) => {
        if (isConfirmed) {
            this.$http.call({
                method: "post",
                url: "Member/Order_DeleteFile",
                data: { key: id }
            }).success((res) => {
                    if (res.Action) {
                        this.getFileUpload(this.fileKey);
                    }
                    else {
                        this.pageService.alertError(res.Message);
                    }
            }).error((res, status) => { });
        }
    });

  }

  getFileUpload() {

    this.$http.call({
        method: "post",
        url: "Member/Order_GetFiles",
        data: { key: this.fileKey }
    }).success((res) => {
        if (this.pageService.checkInSession(res)) {
            this.FileList = res.Data;
        }
    }).error((res, status) => { });

  }

  showAlert(text) {
 this.pageService.alertWarning(text); 
  }

  btnSendMailClick(jobType, docno, key) {

    this.MailKey = key;
    this.MailDocNo = docno;
    this.MailJobType = jobType;
    this.btnMailSubmitText = (jobType === '2' ? 'ส่งใบเสนอเบี้ย' : 'ส่งใบเสนอราคา');
    this.Mail = this.copy(this.MailMaster);
    if (jobType === '2') {
        this.Mail.Subject = this.Mail.Subject.replace('ข้อเสนอ', 'ใบเสนอเบี้ย');
    }
    this.$j('#sendMailModal').modal('show');

  }

  btnMailSubmit() {

    if (this.Mail.To === '' || this.Mail.To === null) {
        this.pageService.alertWarning('โปรดระบุอีเมล์ผู้รับ');
    }
    else if (!this.pageService.isEmail(this.Mail.To)) {
        this.pageService.alertWarning('โปรดระบุอีเมล์ให้ถูกต้อง');
    }
    else if (this.Mail.Subject === '') {
        this.pageService.alertWarning('โปรดระบุชื่อเรื่อง');
    }
    else {
        this.btnMailSubmitText = 'กำลังส่งข้อมูล';
        this.$http.call({
            method: "post",
            url: "Member/Order_SendMail",
            data: {
                id: this.MailKey,
                jobType: this.MailJobType,
                docNo: this.MailDocNo,
                mailFrom: this.Mail.From,
                mailTo: this.Mail.To,
                mailSubject: this.Mail.Subject,
                mailMessage: this.Mail.Message
            }
        }).success((res) => {
            this.btnMailSubmitText = (this.MailJobType === '2' ? 'ส่งใบเสนอเบี้ย' : 'ส่งใบเสนอราคา');
            if (this.pageService.checkInSession(res)) {
                if (res.Action) {
                    this.Send = this.copy(this.SendMaster);
                    this.$j('#sendMailModal').modal('hide');
                    this.pageService.alertSendSuccess('คุณได้' + (this.MailJobType === '2' ? 'ส่งใบเสนอเบี้ย' : 'ส่งใบเสนอราคา') + 'เรียบร้อยแล้ว');
                }
                else { this.pageService.alertError(res.Message); }
            }
        });
    }

  }

}
