import { ChangeDetectionStrategy, Component, inject, OnInit, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { DialogService } from '../../core/dialog.service';
import { BRAND_SHORTCUTS, buildSearchParam, CarFormService } from './car-form';
import { CarFormFields } from './car-form-fields';

/** หน้า "ค้นหาเบี้ยประกันภัยรถยนต์" — โครงเดียวกับ Views/Home/Index.cshtml เดิม */
@Component({
  selector: 'app-check-prem',
  changeDetection: ChangeDetectionStrategy.Default,
  imports: [FormsModule, CarFormFields],
  providers: [CarFormService],
  template: `
    <section class="p0 container-fluid banner home_banner"><div class="about_banner_opacity"><div class="container"><div class="banner_info_about"></div></div></div></section>
    <div class="check_prem"><section class="welcome_sec"><div class="container"><div class="row"><div class="get_touch col-sm-12">
    <h2>ค้นหาเบี้ยประกันภัยรถยนต์</h2>
    @if (cf.form(); as f) {
      <form (ngSubmit)="submit()" class="get-in-touch-form" novalidate>
        <h3><span class="text-danger">*</span> เลือกประเภทประกันภัยรถยนต์</h3>
        <div class="row" style="margin-bottom:0">
          <div class="col-sm-7">
            <div class="well" [class.well-blue]="f.JobType === '1'" [class.well-gray]="f.JobType !== '1'" (click)="cf.jobTypeChanged('1')" style="cursor:pointer;margin-bottom:5px">
              <div class="form-inline">
                <label class="radio iradio">
                  <input type="radio" name="job" value="1" [checked]="f.JobType === '1'" />&nbsp;&nbsp;งานประกันภัยรถยนต์สำหรับลูกค้าทั่วไป
                </label>
              </div>
            </div>
          </div>
          <div class="col-sm-5">
            <div class="well" [class.well-blue]="f.JobType === '2'" [class.well-gray]="f.JobType !== '2'" (click)="cf.jobTypeChanged('2')" style="cursor:pointer;margin-bottom:5px">
              <div class="form-inline">
                <label class="radio iradio">
                  <input type="radio" name="job" value="2" [checked]="f.JobType === '2'" />&nbsp;&nbsp;งานประกันภัยรถยนต์สำหรับลูกค้าโอนเล่มสินเชื่อเงินให้ใจ
                </label>
              </div>
            </div>
          </div>
        </div>
        <div class="text-danger" style="margin-top:0">
          <strong>"สำหรับรถยนต์ป้ายแดง (ใช้น้ำมัน) ปีที่จดทะเบียน {{ year }} กรุณาติดต่อผู้ดูแลพื้นที่ของ MTI"</strong>
        </div>

        <div class="row">
          <div class="col-sm-7">
            <p>&nbsp;</p>
            @for (b of shortcuts; track b) {
              <a (mouseenter)="hover.set(b)" (mouseleave)="hover.set('')">
                <img [src]="'/assets/mti/images/icon-' + b + (hover() === b ? '-over' : '') + '.png'" [alt]="b" (click)="pick(b)" style="cursor:pointer" />
              </a>
            }
          </div>
          <div class="col-sm-5">
            <h3><span class="text-danger">*</span> ประเภทรถการใช้งาน</h3>
            <div class="well" style="padding-bottom: 5px">
              <div class="form-inline">
                <label class="radio iradio">
                  <input type="radio" name="carUse" value="1" checked /> รถยนต์ส่วนบุคคล
                </label>
                <p></p>
              </div>
            </div>
          </div>
        </div>
        <p></p>
        <app-car-form-fields />

        <div class="row">
          <div class="col-sm-3"></div><div class="col-sm-1"></div>
          <div class="col-sm-7">
            <button type="submit" class="blue-black" [disabled]="busy()">
              <h3><span class="fa fa-search"></span> {{ busy() ? 'กำลังค้นหาเบี้ยประกัน ..' : 'ค้นหาเบี้ยประกัน .. คลิ๊ก!!' }}&nbsp;&nbsp;</h3>
            </button>
          </div>
        </div>
      </form>
    }
    </div></div></div></section></div>
  `,
})
export class CheckPrem implements OnInit {
  protected readonly cf = inject(CarFormService);
  private readonly dialog = inject(DialogService);
  private readonly router = inject(Router);

  readonly shortcuts = Object.keys(BRAND_SHORTCUTS);
  readonly hover = signal('');
  readonly busy = signal(false);
  readonly year = new Date().getFullYear();

  ngOnInit() { return this.cf.init(); }

  async pick(name: string) {
    if (!this.cf.form()?.JobType) return void this.dialog.warning('คุณยังไม่ได้เลือกประเภทประกันภัยรถยนต์');
    await this.cf.pickBrandShortcut(name);
  }

  async submit() {
    const f = this.cf.form();
    if (!f) return;
    const checks: [boolean, string][] = [
      [!f.JobType, 'คุณยังไม่ได้เลือกประเภทประกันภัยรถยนต์'], [!f.CarBrand, 'คุณยังไม่ได้เลือกยี่ห้อรถ'],
      [!f.CarModel, 'คุณยังไม่ได้เลือกรุ่นรถ'], [!f.CarProv, 'คุณยังไม่ได้เลือกจังหวัดที่จดทะเบียน'],
      [!f.CarYear, 'คุณยังไม่ได้เลือกปีที่จดทะเบียน'], [!f.EngineSize, 'คุณยังไม่ได้เลือกขนาดเครื่องยนต์'],
      [!f.DoorSize, 'คุณยังไม่ได้เลือกจำนวนประตู'], [!f.Transmission, 'คุณยังไม่ได้เลือกระบบเกียร์'],
      [!f.FuelType, 'คุณยังไม่ได้เลือกเชื้อเพลิง'], [!f.CarBody, 'คุณยังไม่ได้เลือกประเภทรถที่จดทะเบียน'],
      [!f.PolTypeList.some(p => p.ItemChecked), 'คุณยังไม่ได้เลือกประเภทกรมธรรม์'],
      [(f.SaleGroupCode === '800' || f.SaleGroupCode === '192') && !f.SaleType, 'คุณยังไม่ได้เลือกวิธีการนำเสนอขายกรมธรรม์'],
    ];
    const bad = checks.find(c => c[0]);
    if (bad) return void this.dialog.warning(bad[1]);
    this.busy.set(true);
    try {
      if (!(await this.router.navigate(['/search', buildSearchParam(f)]))) this.busy.set(false);
    } catch { this.busy.set(false); }
  }
}
