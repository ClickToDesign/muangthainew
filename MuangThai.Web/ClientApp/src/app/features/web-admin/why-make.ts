// @ts-nocheck
/* สร้างจาก Content/js/app.js (controller WA_WhyMake) และ Views/WebAdmin/WhyMake.cshtml */
import { CommonModule } from '@angular/common';
import { ChangeDetectionStrategy, Component, inject, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { LegacyHttp, LegacyPageService } from '../../core/legacy';
import { ensureAdminLibs } from '../../shared/admin-libs';

declare const jQuery: any;

/** หน้าผู้ดูแลเว็บไซต์ "WhyMake" — โครงเดียวกับเว็บเดิม (ต้องล็อกอินผู้ดูแล) */
@Component({
  selector: 'app-why-make',
  imports: [CommonModule, FormsModule],
  templateUrl: './why-make.html',
  changeDetection: ChangeDetectionStrategy.Default,
})
export class WhyMake implements OnInit {
  [key: string]: any;
  readonly $http = inject(LegacyHttp);
  readonly pageService = inject(LegacyPageService);
  routeParams: any = {};
  Form: any = {}; CTForm: any = {}; DataHD: any = {};
  get f(): any { return this.Form ?? {}; }

  async ngOnInit() {
    await ensureAdminLibs();
    this.init();
  }

  init() {
this.btnFHDSubmitText = 'บันทึกหัวข้อ';
this.btnFCTSubmitText = 'บันทึกเนื้อหา';
this.slimOption = {
    label: 'คลิ๊กเลือกรูปภาพ',
    ratio: '77:71',
    size: { width: 154, height: 142 },
    minSize: { width: 154, height: 142 }
};
this.$http.get("../Data/GetWhyMakeHeader")
    .success((data) => { this.DataHD = data[0]; });
this.getDataContent();
  }

  slimCreate(pic) {

    jQuery('#slimCTFormPicture').remove();
    let data = '<div id="slimCTFormPicture">';
    if (pic !== '') { data += '<img src="../../' + pic + '" alt="">'; }
    data += '<input type="file" name="CTForm_Picture" /></div>';
    jQuery("#divCTFormPicture").append(data);
    jQuery('#slimCTFormPicture').slim(this.slimOption);

  }

  formDataHDSubmit() {

    this.btnFHDSubmitText = 'กำลังบันทึก';
    this.$http.call({
        method: "post",
        url: "WebAdmin/WhyMake_HeaderSubmit",
        data: { textNormal: this.DataHD.TextNormal, textLarge: this.DataHD.TextLarge }
    }).success((data) => {
        if (this.pageService.checkInSession(data)) {
            this.btnFHDSubmitText = 'บันทึกหัวข้อ';
            if (data.Action) {
                this.pageService.alertSuccess('คุณได้ทำการบันทึกรายการเรียบร้อยแล้ว');
            }
            else {
                this.pageService.alertError(data.Message);
            }
        }
    });

  }

  getDataContent() {

    this.$http.get("../Data/GetWhyMakeContent")
        .success((data) => {
            this.DataContList = data;
        });

  }

  btnCTAddClick() {

    this.CTForm = { FormType: 'add', RowID: 0, TextHeader: '', TextContent: '', Picture: '' };
    this.slimCreate('');
    jQuery('#modalWhyMakeCont').modal('show');

  }

  btnCTEditClick(id, head, cont, pic) {

    this.CTForm = { FormType: 'edit', RowID: id, TextHeader: head, TextContent: cont, Picture: pic };
    this.slimCreate(pic);
    jQuery('#modalWhyMakeCont').modal('show');

  }

  btnCTDelClick(id) {

    this.pageService.confirmDelete('คุณต้องการลบรายการที่เลือกใช่หรือไม่ ?', (isConfirmed) => {
        if (isConfirmed) {
            this.$http.call({
                method: "post",
                url: "WebAdmin/WhyMake_ContentDel",
                data: { row: id }
            }).success((data) => {
                if (this.pageService.checkInSession(data)) {
                    if (data.Action) {
                        this.getDataContent();
                    }
                    else {
                        this.pageService.alertError(data.Message);
                    }
                }
            }).error((data, status) => {
                this.pageService.alertError(status);
            });
        }
    });

  }

  btnFCTSubmitClick() {

    if (this.CTForm.TextHeader === '') {
        this.pageService.alertWarning('คุณยังไม่ได้ระบุหัวข้อ');
    }
    else if (this.CTForm.TextContent === '') {
        this.pageService.alertWarning('คุณยังไม่ได้ระบุเนื้อหา');
    }
    else {
        this.btnFCTSubmitText = 'กำลังบันทึก';
        this.$http.call({
            method: "post",
            url: "WebAdmin/WhyMake_ContentSubmit",
            data: { formType: this.CTForm.FormType, rowID: this.CTForm.RowID, textHeader: this.CTForm.TextHeader, textContent: this.CTForm.TextContent, picture: jQuery('input[name=CTForm_Picture]').val() }
        }).success((data) => {
            if (this.pageService.checkInSession(data)) {
                jQuery('#modalWhyMakeCont').modal('hide');
                this.btnFCTSubmitText = 'บันทึกเนื้อหา';
                if (data.Action) {
                    this.pageService.alertSuccess('คุณได้ทำการบันทึกรายการเรียบร้อยแล้ว');
                    this.getDataContent();
                }
                else {
                    this.pageService.alertError(data.Message);
                }
            }
        });
    }

  }

}
