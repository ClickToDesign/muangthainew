import { Component, inject, input, OnInit, signal } from '@angular/core';
import { Router } from '@angular/router';
import { ApiResult, ApiService } from '../../core/api.service';
import { isPhoneNumber } from '../../core/dates';
import { DialogService } from '../../core/dialog.service';
import { SessionService } from '../../core/session.service';
import { isEmail } from '../../core/validators';
import { Field } from '../../shared/field';

type Obj = Record<string, any>;
type FieldDef = { label: string; key: string; type?: 'text' | 'email' | 'tel' | 'textarea' };
type Section = { title: string; fields: FieldDef[] };

/** กลุ่มฟิลด์ของใบคำขอ (ตรงกับ MTI_PolOrder ฝั่งเซิร์ฟเวอร์) — กำหนดเป็นข้อมูลเพื่อให้ฟอร์มยาวดูแลง่าย */
const SECTIONS: Section[] = [
  { title: 'ผู้เอาประกันภัย', fields: [
    { label: 'คำนำหน้า', key: 'InsuredTitle' }, { label: 'ชื่อ', key: 'InsuredName' }, { label: 'นามสกุล', key: 'InsuredSurname' },
    { label: 'เลขบัตร/นิติบุคคล/Passport', key: 'InsuredUniqueID' }, { label: 'วันเกิด (dd/MM/yyyy)', key: 'BirthDt' },
    { label: 'เบอร์มือถือ', key: 'MobilePhoneNumber', type: 'tel' }, { label: 'เบอร์บ้าน', key: 'PhoneNumber', type: 'tel' },
    { label: 'อีเมล์', key: 'EmailAddr', type: 'email' }] },
  { title: 'ที่อยู่ตามทะเบียนบ้าน', fields: [
    { label: 'เลขที่', key: 'HouseNo' }, { label: 'หมู่บ้าน', key: 'VillageName' }, { label: 'หมู่ที่', key: 'VillageNo' }, { label: 'ซอย', key: 'Lane' },
    { label: 'ถนน', key: 'Road' }, { label: 'แขวง/ตำบล', key: 'SubDistrict' }, { label: 'เขต/อำเภอ', key: 'District' }, { label: 'จังหวัด', key: 'Province' },
    { label: 'รหัสไปรษณีย์', key: 'PostalCode' }] },
  { title: 'ที่ทำงาน / รายได้', fields: [
    { label: 'ชื่อสถานที่ทำงาน', key: 'Work_CompName' }, { label: 'เลขที่', key: 'Work_HouseNo' }, { label: 'ชั้น', key: 'Work_Floor' }, { label: 'อาคาร', key: 'Work_Building' },
    { label: 'ซอย', key: 'Work_Lane' }, { label: 'ถนน', key: 'Work_Road' }, { label: 'แขวง/ตำบล', key: 'Work_SubDistrict' }, { label: 'เขต/อำเภอ', key: 'Work_District' },
    { label: 'จังหวัด', key: 'Work_Province' }, { label: 'รหัสไปรษณีย์', key: 'Work_PostalCode' }, { label: 'รายได้ต่อเดือน', key: 'IncomePerMonth' }] },
  { title: 'ใบเสร็จ / ผู้รับผลประโยชน์', fields: [
    { label: 'ออกใบเสร็จในนาม', key: 'ReceiptName' }, { label: 'ที่อยู่ใบเสร็จ', key: 'ReceiptAddr', type: 'textarea' }, { label: 'ผู้รับผลประโยชน์ (รหัส)', key: 'Beneficiaries' },
    { label: 'วันที่ส่งรูป', key: 'SendImageDate' }, { label: 'ช่วงเวลาติดต่อ', key: 'ContactTime' }, { label: 'ผู้ติดต่อตรวจสภาพ', key: 'CarInspectionName' }] },
  { title: 'ที่อยู่ปัจจุบัน', fields: [
    { label: 'เลขที่', key: 'Cont_HouseNo' }, { label: 'หมู่บ้าน', key: 'Cont_VillageName' }, { label: 'หมู่ที่', key: 'Cont_VillageNo' },
    { label: 'ซอย', key: 'Cont_Lane' }, { label: 'ถนน', key: 'Cont_Road' }, { label: 'แขวง/ตำบล', key: 'Cont_SubDistrict' },
    { label: 'เขต/อำเภอ', key: 'Cont_District' }, { label: 'จังหวัด', key: 'Cont_Province' }, { label: 'รหัสไปรษณีย์', key: 'Cont_PostalCode' },
    { label: 'เบอร์มือถือ', key: 'Cont_MobilePhone', type: 'tel' }, { label: 'เบอร์บ้าน', key: 'Cont_PhoneNumber', type: 'tel' },
    { label: 'อีเมล์', key: 'Cont_EmailAddr', type: 'email' }] },
  { title: 'รถยนต์', fields: [
    { label: 'ยี่ห้อ', key: 'Manufacturer' }, { label: 'รุ่น', key: 'Model' }, { label: 'ปีรถ', key: 'RegisteredYear' },
    { label: 'จำนวนที่นั่ง', key: 'SeatingCapacity' }, { label: 'เลขตัวถัง', key: 'ChassisSerialNumber' },
    { label: 'เลขเครื่องยนต์', key: 'EngineSerialNumber' }, { label: 'เลขทะเบียน', key: 'Registration' },
    { label: 'จังหวัดทะเบียน', key: 'RegisteredProvCd' }, { label: 'เบอร์ผู้ติดต่อตรวจสภาพ', key: 'CarInspectionContract', type: 'tel' }] },
  { title: 'ผู้ขับขี่ที่ 1', fields: [{ label: 'คำนำหน้า', key: 'Driver1_InsuredTitle' }, { label: 'ชื่อ', key: 'Driver1_InsuredName' }, { label: 'นามสกุล', key: 'Driver1_InsuredSurname' }, { label: 'วันเกิด', key: 'Driver1_BirthDt' }, { label: 'เลขบัตรประชาชน', key: 'Driver1_InsuredUniqueID' }, { label: 'เลขที่ใบขับขี่', key: 'Driver1_LicenseNumber' }, { label: 'ที่อยู่', key: 'Driver1_Addr' }, { label: 'แขวง/ตำบล', key: 'Driver1_SubDistrict' }, { label: 'เขต/อำเภอ', key: 'Driver1_District' }, { label: 'จังหวัด', key: 'Driver1_Province' }, { label: 'รหัสไปรษณีย์', key: 'Driver1_PostalCode' }, { label: 'มือถือ', key: 'Driver1_MobilePhoneNumber', type: 'tel' }, { label: 'เบอร์บ้าน', key: 'Driver1_PhoneNumber', type: 'tel' }, { label: 'เบอร์ที่ทำงาน', key: 'Driver1_OfficePhoneNumber', type: 'tel' }, { label: 'อีเมล์', key: 'Driver1_Email', type: 'email' }] },
  { title: 'ผู้ขับขี่ที่ 2', fields: [{ label: 'คำนำหน้า', key: 'Driver2_InsuredTitle' }, { label: 'ชื่อ', key: 'Driver2_InsuredName' }, { label: 'นามสกุล', key: 'Driver2_InsuredSurname' }, { label: 'วันเกิด', key: 'Driver2_BirthDt' }, { label: 'เลขบัตรประชาชน', key: 'Driver2_InsuredUniqueID' }, { label: 'เลขที่ใบขับขี่', key: 'Driver2_LicenseNumber' }, { label: 'ที่อยู่', key: 'Driver2_Addr' }, { label: 'แขวง/ตำบล', key: 'Driver2_SubDistrict' }, { label: 'เขต/อำเภอ', key: 'Driver2_District' }, { label: 'จังหวัด', key: 'Driver2_Province' }, { label: 'รหัสไปรษณีย์', key: 'Driver2_PostalCode' }, { label: 'มือถือ', key: 'Driver2_MobilePhoneNumber', type: 'tel' }, { label: 'เบอร์บ้าน', key: 'Driver2_PhoneNumber', type: 'tel' }, { label: 'เบอร์ที่ทำงาน', key: 'Driver2_OfficePhoneNumber', type: 'tel' }, { label: 'อีเมล์', key: 'Driver2_Email', type: 'email' }] },
  { title: 'อื่นๆ', fields: [
    { label: 'รหัสพนักงานขาย', key: 'SaleCode' }, { label: 'ผู้ดูแล', key: 'AgencyEmployee' }, { label: 'หมายเหตุ', key: 'RemarkText', type: 'textarea' }] },
];

/** แก้ไข/ดูรายละเอียดใบคำขอ: /order-detail/:formType/:id */
@Component({
  selector: 'app-order-detail',
  imports: [Field],
  template: `
    <h2>รายละเอียดใบคำขอ</h2>
    @if (data(); as d) {
      <p>เลขที่ข้อเสนอ {{ d['QNumPremium'] }} · แบบประกัน {{ d['CampaignCode'] }} · เบี้ย {{ d['CurrentTermAmt'] }} บาท · ระยะเวลา {{ d['EffectiveDt'] }} – {{ d['ExpirationDt'] }}</p>
      <form (submit)="$event.preventDefault(); save()" class="stack">
        @for (s of sections; track s.title) {
          <fieldset [disabled]="!d['IsEdit']"><legend>{{ s.title }}</legend>
            @for (f of s.fields; track f.key) { <app-field [label]="f.label" [model]="d" [key]="f.key" [type]="f.type ?? 'text'" [disabled]="!d['IsEdit']" /> }
          </fieldset>
        }
        <div class="actions">
          @if (d['IsEdit']) { <button type="submit" [disabled]="saving()">{{ saving() ? 'กำลังบันทึก' : 'บันทึกข้อมูล' }}</button> }
          <button type="button" (click)="back()">กลับ</button>
        </div>
      </form>
    } @else { <p>กำลังโหลด ...</p> }
  `,
})
export class OrderDetail implements OnInit {
  private readonly api = inject(ApiService);
  private readonly dialog = inject(DialogService);
  private readonly session = inject(SessionService);
  private readonly router = inject(Router);

  readonly formType = input<string>('edit');
  readonly id = input.required<string>();
  readonly data = signal<Obj | null>(null);
  readonly saving = signal(false);
  readonly sections = SECTIONS;

  async ngOnInit() {
    const res = await this.api.get<Obj & { InSession?: boolean }>('/Member/OrderDetail_GetData', { id: decodeURIComponent(this.id()) });
    if (this.session.check(res)) this.data.set(res);
  }

  private validate(d: Obj): string {
    if (!d['InsuredName']) return 'โปรดระบุชื่อผู้ประกัน';
    if (!d['InsuredUniqueID']) return 'โปรดระบุเลขบัตรประชาชน/เลขที่นิติบุคคล';
    for (const k of ['EmailAddr', 'Cont_EmailAddr', 'Driver1_Email', 'Driver2_Email'])
      if (d[k] && !isEmail(d[k])) return `โปรดระบุอีเมล์ให้ถูกต้อง (${k})`;
    if (!isPhoneNumber(d['Cont_MobilePhone'], 10, true)) return 'โปรดระบุเบอร์มือถือในที่อยู่ปัจจุบันให้ถูกต้อง';
    for (const k of ['MobilePhoneNumber', 'Driver1_MobilePhoneNumber', 'Driver2_MobilePhoneNumber', 'CarInspectionContract'])
      if (!isPhoneNumber(d[k], 10, false)) return `โปรดระบุเบอร์โทรให้ถูกต้อง (${k})`;
    for (const k of ['PhoneNumber', 'Cont_PhoneNumber'])
      if (!isPhoneNumber(d[k], 9, false)) return `โปรดระบุเบอร์โทรบ้านให้ถูกต้อง (${k})`;
    return '';
  }

  async save() {
    const d = this.data();
    if (!d) return;
    const bad = this.validate(d);
    if (bad) return void this.dialog.warning(bad);
    this.saving.set(true);
    try {
      const res = await this.api.post<ApiResult>('/Member/OrderDetail_Submit', { id: decodeURIComponent(this.id()), model: d });
      if (!this.session.check(res)) return;
      if (res.Action) { await this.dialog.success('บันทึกข้อมูลเรียบร้อยแล้ว'); await this.router.navigateByUrl('/order'); }
      else await this.dialog.error(res.Message ?? 'บันทึกไม่สำเร็จ');
    } finally { this.saving.set(false); }
  }

  back() { void this.router.navigateByUrl('/order'); }
}
