// @ts-nocheck
/* สร้างจาก Content/js/app.js (controller WA_SlideHome) และ Views/WebAdmin/SlideHome.cshtml */
import { CommonModule } from '@angular/common';
import { ChangeDetectionStrategy, Component, inject, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { LegacyHttp, LegacyPageService } from '../../core/legacy';
import { ensureAdminLibs } from '../../shared/admin-libs';

declare const jQuery: any;

/** หน้าผู้ดูแลเว็บไซต์ "SlideHome" — โครงเดียวกับเว็บเดิม (ต้องล็อกอินผู้ดูแล) */
@Component({
  selector: 'app-slide-home',
  imports: [CommonModule, FormsModule],
  templateUrl: './slide-home.html',
  changeDetection: ChangeDetectionStrategy.Default,
})
export class SlideHome implements OnInit {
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
this.getSlideHomeData();
this.slimOption = {
    label: 'คลิ๊กเลือกรูปภาพ',
    ratio: '1920:763',
    size: { width: 1920, height: 763 },
    minSize: { width: 800, height: 318 }
};
  }

  getSlideHomeData() {

    this.$http.get("../Data/GetSlideHome").success((data) => { this.DataList = data; });

  }

  slimCreate(pic) {

    jQuery('#slimSlideHomePic').remove();
    let data = '<div id="slimSlideHomePic">';
    if (pic !== '') { data += '<img src="../../' + pic + '" alt="">'; }
    data += '<input type="file" name="SlideHomePic" /></div>';
    jQuery("#divSlideHomePic").append(data);
    jQuery('#slimSlideHomePic').slim(this.slimOption);

  }

  btnAddClick() {

    this.slimCreate('');
    this.Form = { FormType: 'add', RowID: 0, HeadText1: '', HeadText2: '', DetailText1: '', DetailText2: '' };
    jQuery('#modalSlideHome').modal('show');

  }

  btnEditClick(id) {

    let data = this.DataList;
    for (let i = 0; i < data.length; i++) {
        if (data[i].RowID === id) {
            this.slimCreate(data[i].SlidePic);
            this.Form = { FormType: 'edit', RowID: data[i].RowID, HeadText1: data[i].SlideHeadText_1, HeadText2: data[i].SlideHeadText_2, DetailText1: data[i].SlideDetailText_1, DetailText2: data[i].SlideDetailText_2 };
            break;
        }
    }
    jQuery('#modalSlideHome').modal('show');

  }

  btnDelClick(id) {

    this.pageService.confirmDelete('คุณต้องการลบรายการที่เลือกใช่หรือไม่ ?', (isConfirmed) => {
        if (isConfirmed) {
            this.$http.call({
                method: "post",
                url: "WebAdmin/SlideHome_Delete",
                data: { row: id }
            }).success((data) => {
                if (this.pageService.checkInSession(data)) {
                    if (data.Action) {
                        this.getSlideHomeData();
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

    let picture = jQuery('input[name=SlideHomePic]').val();
    if (picture === '') {
        this.pageService.alertWarning('คุณยังไม่ได้เลือกรูปภาพ');
    }
    else {
        this.btnModalSubmitText = 'กำลังบันทึก';
        this.$http.call({
            method: "post",
            url: "WebAdmin/SlideHome_Submit",
            data: { formType: this.Form.FormType, rowID: this.Form.RowID, headText1: this.Form.HeadText1, headText2: this.Form.HeadText2, detailText1: this.Form.DetailText1, detailText2: this.Form.DetailText2, picture: picture }
        }).success((data) => {
            if (this.pageService.checkInSession(data)) {
                jQuery('#modalSlideHome').modal('hide');
                this.btnModalSubmitText = 'บันทึก';
                if (data.Action) {
                    this.pageService.alertSuccess('คุณได้ทำการบันทึกรายการเรียบร้อยแล้ว');
                    this.getSlideHomeData();
                }
                else {
                    this.pageService.alertError(data.Message);
                }
            }
        });
    }

  }

}
