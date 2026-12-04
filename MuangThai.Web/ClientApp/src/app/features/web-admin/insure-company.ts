// @ts-nocheck
/* สร้างจาก Content/js/app.js (controller WA_InsureComp) และ Views/WebAdmin/InsureCompany.cshtml */
import { CommonModule } from '@angular/common';
import { ChangeDetectionStrategy, Component, inject, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { LegacyHttp, LegacyPageService } from '../../core/legacy';
import { ensureAdminLibs } from '../../shared/admin-libs';

declare const jQuery: any;

/** หน้าผู้ดูแลเว็บไซต์ "InsureCompany" — โครงเดียวกับเว็บเดิม (ต้องล็อกอินผู้ดูแล) */
@Component({
  selector: 'app-insure-company',
  imports: [CommonModule, FormsModule],
  templateUrl: './insure-company.html',
  changeDetection: ChangeDetectionStrategy.Default,
})
export class InsureCompany implements OnInit {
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
this.btnModalSubmitText = 'บันทึก';
this.getInsCompData();
this.slimOption = {
    label: 'คลิ๊กเลือกรูปภาพ',
    ratio: '34:25',
    size: { width: 170, height: 125 },
    minSize: { width: 170, height: 125 }
};
  }

  getInsCompData() {

    this.$http.get("../Data/GetInsCompany").success((data) => { this.DataList = data; });

  }

  slimCreate() {

    jQuery('#slimInsCompPicture').remove();
    let data = '<div id="slimInsCompPicture">';
    data += '<input type="file" name="InsCompPicture" /></div>';
    jQuery("#divInsCompPicture").append(data);
    jQuery('#slimInsCompPicture').slim(this.slimOption);

  }

  btnAddClick() {

    this.slimCreate();
    jQuery('#modalInsComp').modal('show');

  }

  btnDelClick(id) {

    this.pageService.confirmDelete('คุณต้องการลบรายการที่เลือกใช่หรือไม่ ?', (isConfirmed) => {
        if (isConfirmed) {
            this.$http.call({
                method: "post",
                url: "WebAdmin/InsureCompany_Delete",
                data: { row: id }
            }).success((data) => {
                if (this.pageService.checkInSession(data)) {
                    if (data.Action) {
                        this.getInsCompData();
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

  btnModalSubmitClick() {

    let picture = jQuery('input[name=InsCompPicture]').val();
    if (picture === '') {
        this.pageService.alertWarning('คุณยังไม่ได้เลือกรูปภาพ');
    }
    else {
        this.btnModalSubmitText = 'กำลังบันทึก';
        this.$http.call({
            method: "post",
            url: "WebAdmin/InsureCompany_Submit",
            data: { picture: picture }
        }).success((data) => {
            if (this.pageService.checkInSession(data)) {
                jQuery('#modalInsComp').modal('hide');
                this.btnModalSubmitText = 'บันทึก';
                if (data.Action) {
                    this.pageService.alertSuccess('คุณได้ทำการบันทึกรายการเรียบร้อยแล้ว');
                    this.getInsCompData();
                }
                else {
                    this.pageService.alertError(data.Message);
                }
            }
        });
    }

  }

}
