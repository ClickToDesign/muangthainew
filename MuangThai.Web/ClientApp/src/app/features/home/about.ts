import { ChangeDetectionStrategy, Component, inject, OnInit, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { AuthService } from '../../core/auth.service';
import { LegacyPageService } from '../../core/legacy';
import { ApiService } from '../../core/api.service';

interface AboutItem { RowID: number; AboutDetail: string; }

@Component({
  selector: 'app-about',
  imports: [RouterLink, FormsModule],
  changeDetection: ChangeDetectionStrategy.Default,
  template: `
    <div class="page-about">
      <section class="p0 container-fluid banner about_banner">
        <div class="about_banner_opacity"><div class="container"><div class="banner_info_about">
          <h1>เกี่ยวกับบริษัทฯ</h1>
          <ul>
            <li><a routerLink="/">หน้าหลัก</a></li>
            <li><i class="fa fa-angle-right"></i></li>
            <li>เกี่ยวกับบริษัทฯ</li>
          </ul>
        </div></div></div>
      </section>
      <section class="our_advisor_inner_sec">
        <div class="container">
          <div class="advisor_inner_title pull-left">
            <h2>บริษัท เมืองไทยประกันภัย จำกัด (มหาชน)</h2>
            @for (item of items(); track item.RowID) {
              @if (auth.me().IsAdmin) {
                <p><a (click)="btnEditClick(item)" href="javascript:;" class="red">แก้ไขข้อมูล <i class="fa fa-edit"></i></a></p>
                <p>&nbsp;</p>
              }
              <div [innerHTML]="item.AboutDetail"></div>
            }
          </div>
        </div>
      </section>
      <p>&nbsp;</p>
      @if (auth.me().IsAdmin) {
        <div id="modalAbout" class="modal fade bs-example-modal-lg" [class.in]="showModal" [style.display]="showModal ? 'block' : 'none'" tabindex="-1" role="dialog">
          <div class="modal-dialog modal-lg" role="document">
            <div class="modal-content">
              <div class="modal-header">
                <button type="button" class="close" (click)="showModal = false" aria-label="Close"><span aria-hidden="true">&times;</span></button>
                <h4 class="modal-title">ข้อมูลเกี่ยวกับบริษัทฯ</h4>
              </div>
              <div class="modal-body">
                <div class="row"><div class="col-sm-12">
                  <div class="form-group">
                    <h4 class="text-blue">รายละเอียด :</h4>
                    <textarea class="form-control" rows="14" name="detail" [(ngModel)]="formDetail"></textarea>
                  </div>
                </div></div>
              </div>
              <div class="modal-footer">
                <button (click)="btnModalSubmitClick()" type="button" class="btn btn-success" [disabled]="btnModalSubmitText !== 'บันทึก'">
                  <i class="glyphicon glyphicon-floppy-saved" [hidden]="btnModalSubmitText !== 'บันทึก'"></i><i class="glyphicon glyphicon-refresh spinning" [hidden]="btnModalSubmitText === 'บันทึก'"></i>&nbsp;{{ btnModalSubmitText }}
                </button>
                <button type="button" class="btn btn-danger" (click)="showModal = false"><i class="glyphicon glyphicon-floppy-remove"></i>&nbsp;ยกเลิก</button>
              </div>
            </div>
          </div>
        </div>
      }
    </div>
  `,
})
export class About implements OnInit {
  private readonly api = inject(ApiService);
  readonly items = signal<AboutItem[]>([]);
  protected readonly auth = inject(AuthService);
  private readonly page = inject(LegacyPageService);
  showModal = false; formDetail = ''; rowId = 0; btnModalSubmitText = 'บันทึก';

  btnEditClick(item: AboutItem) { this.rowId = item.RowID; this.formDetail = item.AboutDetail; this.showModal = true; }
  async btnModalSubmitClick() {
    this.btnModalSubmitText = 'กำลังบันทึก';
    try {
      const res = await this.api.post<{ Action: boolean; Message: string }>('/Home/About_Submit', { rowID: this.rowId, aboutDetail: this.formDetail });
      this.btnModalSubmitText = 'บันทึก';
      if (res.Action) { this.showModal = false; void this.page.alertSuccess('คุณได้ทำการบันทึกรายการเรียบร้อยแล้ว'); this.items.set(await this.api.get<AboutItem[]>('/Home/About_GetData')); }
      else void this.page.alertError(res.Message);
    } catch { this.btnModalSubmitText = 'บันทึก'; void this.page.alertError('บันทึกไม่สำเร็จ'); }
  }

  async ngOnInit() {
    this.items.set(await this.api.get<AboutItem[]>('/Home/About_GetData'));
  }
}
