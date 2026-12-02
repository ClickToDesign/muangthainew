import { Component, inject, input, OnInit, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { ApiResult, ApiService } from '../../core/api.service';
import { coverageDays, formatAppDate, isPhoneNumber, parseAppDate } from '../../core/dates';
import { DialogService } from '../../core/dialog.service';
import { SessionService } from '../../core/session.service';
import { isEmail } from '../../core/validators';
import { Field } from '../../shared/field';

type Obj = Record<string, any>;
interface BuyData extends ApiResult {
  Model: Obj; Package: Obj; IsAgent: boolean; CarBrandName: string; CarModelName: string; CarYear: string; RateGroupName: string;
}
const opt = (list: string[]) => list.map(x => ({ value: x, text: x }));

/** หน้าสร้างใบคำขอ/ใบเสนอเบี้ย: /buy-insure/:jobType/:carBrand/:carModel/:carYear/:engineSize/:key[/:quotationNo] */
@Component({
  selector: 'app-buy-insure',
  imports: [FormsModule, Field],
  template: `
    @if (form(); as f) {
      <h2>{{ jobType() === '2' ? 'สร้างใบข้อเสนอสินเชื่อรถยนต์' : 'สร้างใบคำขอเพื่อชำระเงิน' }}</h2>
      <p>รถ: {{ carBrandName }} {{ carModelName }} ปี {{ carYear }} @if (rateGroupName) { ({{ rateGroupName }}) }
        — แบบประกัน {{ pkg()['CampaignCode'] }} เบี้ย {{ pkg()['NetPremium'] }} บาท</p>

      <form (ngSubmit)="submit()" class="stack">
        <fieldset><legend>ข้อมูลผู้เอาประกัน</legend>
          <label>ประเภทผู้เอาประกัน
            <select name="InsuredType" [(ngModel)]="f['InsuredType']">
              <option value="1">บุคคลธรรมดา</option><option value="2">นิติบุคคล</option><option value="3">ชาวต่างชาติ (Passport)</option>
            </select>
          </label>
          <app-field label="คำนำหน้า" [model]="f" key="InsuredTitle" [options]="titles()" />
          <app-field label="ชื่อ" [model]="f" key="InsuredName" />
          @if (f['InsuredType'] !== '2') { <app-field label="นามสกุล" [model]="f" key="InsuredSurname" /> }
          <app-field [label]="f['InsuredType'] === '2' ? 'เลขที่นิติบุคคล' : f['InsuredType'] === '3' ? 'Passport No' : 'เลขบัตรประชาชน'" [model]="f" key="InsuredUniqueID" />
          @if (f['InsuredType'] !== '2') {
            <app-field label="วันเกิด (dd/MM/yyyy)" [model]="f" key="BirthDt" />
            <app-field label="อาชีพ" [model]="f" key="OccupationID" [options]="occupations()" />
          }
          <app-field label="อีเมล์" [model]="f" key="EmailAddr" type="email" />
          <app-field label="เบอร์มือถือ" [model]="f" key="MobilePhoneNumber" type="tel" />
          <app-field label="เบอร์บ้าน" [model]="f" key="PhoneNumber" type="tel" />
        </fieldset>

        <fieldset><legend>ที่อยู่ตามทะเบียนบ้าน</legend>
          <app-field label="เลขที่" [model]="f" key="HouseNo" /><app-field label="หมู่บ้าน" [model]="f" key="VillageName" />
          <app-field label="หมู่ที่" [model]="f" key="VillageNo" /><app-field label="ซอย" [model]="f" key="Lane" />
          <app-field label="ถนน" [model]="f" key="Road" /><app-field label="แขวง/ตำบล" [model]="f" key="SubDistrict" />
          <app-field label="เขต/อำเภอ" [model]="f" key="District" /><app-field label="จังหวัด" [model]="f" key="Province" [options]="provinces()" />
          <app-field label="รหัสไปรษณีย์" [model]="f" key="PostalCode" />
          <app-field label="เบอร์ที่ทำงาน" [model]="f" key="OfficePhoneNumber" type="tel" />
        </fieldset>

        <fieldset><legend>ที่ทำงาน</legend>
          <app-field label="ชื่อสถานที่ทำงาน" [model]="f" key="Work_CompName" /><app-field label="เลขที่" [model]="f" key="Work_HouseNo" />
          <app-field label="ชั้น" [model]="f" key="Work_Floor" /><app-field label="อาคาร" [model]="f" key="Work_Building" />
          <app-field label="ซอย" [model]="f" key="Work_Lane" /><app-field label="ถนน" [model]="f" key="Work_Road" />
          <app-field label="แขวง/ตำบล" [model]="f" key="Work_SubDistrict" /><app-field label="เขต/อำเภอ" [model]="f" key="Work_District" />
          <app-field label="จังหวัด" [model]="f" key="Work_Province" [options]="provinces()" /><app-field label="รหัสไปรษณีย์" [model]="f" key="Work_PostalCode" />
          <app-field label="รายได้ต่อเดือน" [model]="f" key="IncomePerMonth" />
        </fieldset>

        <fieldset><legend>ผู้รับผลประโยชน์ / ใบเสร็จ</legend>
          <app-field label="ผู้รับผลประโยชน์" [model]="f" key="Beneficiaries" [options]="benefits()" />
          <app-field label="ออกใบเสร็จในนาม" [model]="f" key="ReceiptName" />
          <app-field label="ที่อยู่ใบเสร็จ" [model]="f" key="ReceiptAddr" type="textarea" />
          <app-field label="สาขา/รหัสสาขาผู้เอาประกัน" [model]="f" key="InsuredBranchName" />
          <app-field label="รหัสพนักงานขาย" [model]="f" key="SaleCode" />
        </fieldset>

        <fieldset><legend>ที่อยู่ปัจจุบัน</legend>
          <app-field label="เลขที่" [model]="f" key="Cont_HouseNo" />
          <app-field label="หมู่บ้าน" [model]="f" key="Cont_VillageName" />
          <app-field label="หมู่ที่" [model]="f" key="Cont_VillageNo" />
          <app-field label="ซอย" [model]="f" key="Cont_Lane" />
          <app-field label="ถนน" [model]="f" key="Cont_Road" />
          <app-field label="จังหวัด" [model]="f" key="Cont_Province" [options]="provinces()" (changed)="provinceChanged()" />
          <app-field label="เขต/อำเภอ" [model]="f" key="Cont_District" [options]="districts()" (changed)="districtChanged()" />
          <app-field label="แขวง/ตำบล" [model]="f" key="Cont_SubDistrict" [options]="subDistricts()" (changed)="subDistrictChanged()" />
          <app-field label="รหัสไปรษณีย์" [model]="f" key="Cont_PostalCode" [options]="zipcodes()" />
          <app-field label="เบอร์มือถือ" [model]="f" key="Cont_MobilePhone" type="tel" />
          <app-field label="เบอร์บ้าน" [model]="f" key="Cont_PhoneNumber" type="tel" />
          <app-field label="อีเมล์" [model]="f" key="Cont_EmailAddr" type="email" />
        </fieldset>

        <fieldset><legend>ข้อมูลรถยนต์</legend>
          <app-field label="จำนวนที่นั่ง" [model]="f" key="SeatingCapacity" />
          <app-field label="เลขตัวถัง" [model]="f" key="ChassisSerialNumber" />
          <app-field label="เลขเครื่องยนต์" [model]="f" key="EngineSerialNumber" />
          <app-field label="เลขทะเบียน" [model]="f" key="Registration" />
          <app-field label="ทะเบียนจังหวัด" [model]="f" key="RegisteredProvCd" [options]="carProvinces()" [disabled]="provLocked()" />
          <app-field label="ประเภททะเบียน" [model]="f" key="LicensePlateType" [options]="plateTypes" />
          <app-field label="เบอร์โทรผู้ติดต่อ (ตรวจสภาพรถ)" [model]="f" key="CarInspectionContract" type="tel" />
        </fieldset>

        <fieldset><legend>ผู้ขับขี่ที่ 1</legend>
          <app-field label="คำนำหน้า" [model]="f" key="Driver1_InsuredTitle" />
          <app-field label="ชื่อ" [model]="f" key="Driver1_InsuredName" />
          <app-field label="นามสกุล" [model]="f" key="Driver1_InsuredSurname" />
          <app-field label="วันเกิด (dd/MM/yyyy)" [model]="f" key="Driver1_BirthDt" />
          <app-field label="เลขบัตรประชาชน" [model]="f" key="Driver1_InsuredUniqueID" />
          <app-field label="เลขที่ใบขับขี่" [model]="f" key="Driver1_LicenseNumber" />
          <app-field label="ที่อยู่" [model]="f" key="Driver1_Addr" />
          <app-field label="แขวง/ตำบล" [model]="f" key="Driver1_SubDistrict" />
          <app-field label="เขต/อำเภอ" [model]="f" key="Driver1_District" />
          <app-field label="จังหวัด" [model]="f" key="Driver1_Province" />
          <app-field label="รหัสไปรษณีย์" [model]="f" key="Driver1_PostalCode" />
          <app-field label="อาชีพ" [model]="f" key="Driver1_OccupationID" [options]="occupations()" />
          <app-field label="เบอร์มือถือ" [model]="f" key="Driver1_MobilePhoneNumber" type="tel" />
          <app-field label="เบอร์บ้าน" [model]="f" key="Driver1_PhoneNumber" type="tel" />
          <app-field label="เบอร์ที่ทำงาน" [model]="f" key="Driver1_OfficePhoneNumber" type="tel" />
          <app-field label="อีเมล์" [model]="f" key="Driver1_Email" type="email" />
        </fieldset>

        <fieldset><legend>ผู้ขับขี่ที่ 2</legend>
          <app-field label="คำนำหน้า" [model]="f" key="Driver2_InsuredTitle" />
          <app-field label="ชื่อ" [model]="f" key="Driver2_InsuredName" />
          <app-field label="นามสกุล" [model]="f" key="Driver2_InsuredSurname" />
          <app-field label="วันเกิด (dd/MM/yyyy)" [model]="f" key="Driver2_BirthDt" />
          <app-field label="เลขบัตรประชาชน" [model]="f" key="Driver2_InsuredUniqueID" />
          <app-field label="เลขที่ใบขับขี่" [model]="f" key="Driver2_LicenseNumber" />
          <app-field label="ที่อยู่" [model]="f" key="Driver2_Addr" />
          <app-field label="แขวง/ตำบล" [model]="f" key="Driver2_SubDistrict" />
          <app-field label="เขต/อำเภอ" [model]="f" key="Driver2_District" />
          <app-field label="จังหวัด" [model]="f" key="Driver2_Province" />
          <app-field label="รหัสไปรษณีย์" [model]="f" key="Driver2_PostalCode" />
          <app-field label="อาชีพ" [model]="f" key="Driver2_OccupationID" [options]="occupations()" />
          <app-field label="เบอร์มือถือ" [model]="f" key="Driver2_MobilePhoneNumber" type="tel" />
          <app-field label="เบอร์บ้าน" [model]="f" key="Driver2_PhoneNumber" type="tel" />
          <app-field label="เบอร์ที่ทำงาน" [model]="f" key="Driver2_OfficePhoneNumber" type="tel" />
          <app-field label="อีเมล์" [model]="f" key="Driver2_Email" type="email" />
        </fieldset>

        <fieldset><legend>ระยะเวลาคุ้มครอง</legend>
          <label>วันเริ่มคุ้มครอง (dd/MM/yyyy)
            <input name="EffectiveDt" [value]="f['EffectiveDt'] ?? ''" (change)="effectiveChanged($any($event.target).value)" />
          </label>
          <app-field label="วันสิ้นสุด" [model]="f" key="ExpirationDt" [disabled]="true" />
          <label><input type="checkbox" name="BuyCompulsory" [checked]="!!f['BuyCompulsory']" (change)="toggleCompulsory($any($event.target).checked)" /> ซื้อ พ.ร.บ. ด้วย</label>
          @if (f['BuyCompulsory']) {
            <label>ช่วงคุ้มครอง พ.ร.บ.
              <select name="cpMode" [ngModel]="cpMode()" (ngModelChange)="setCpMode($event)">
                <option value="1">เหมือนภาคสมัครใจ</option><option value="2">กำหนดเอง</option>
              </select>
            </label>
            @if (cpMode() === '2') {
              <label>วันเริ่ม พ.ร.บ. <input name="CPEffectiveDt" [value]="f['CPEffectiveDt'] ?? ''" (change)="cpDateChanged('CPEffectiveDt', $any($event.target).value)" /></label>
              <label>วันสิ้นสุด พ.ร.บ. <input name="CPExpirationDt" [value]="f['CPExpirationDt'] ?? ''" (change)="cpDateChanged('CPExpirationDt', $any($event.target).value)" /></label>
            }
            <p>เบี้ย พ.ร.บ.: @if (cpLoading()) { กำลังคำนวณ ... } @else if (cpError()) { <span class="danger">{{ cpError() }}</span> } @else { {{ f['CPNetPrem'] }} บาท ({{ cpDays() }} วัน) }</p>
          }
          <p><strong>เบี้ยรวม: {{ netTotal() }} บาท</strong></p>
        </fieldset>

        @if (pkg()['CampaignCode'] === 'KB2PG') {
          <fieldset><legend>เอกสารแนบ (สำเนาสมุดบัญชีเงินฝากธนาคาร)</legend>
            <input type="file" (change)="upload($event)" />
            <ul>@for (n of attached(); track n) { <li>{{ n }}</li> }</ul>
          </fieldset>
        }
        @if (pkg()['ClassNo'] === 1 && jobType() !== '2') {
          <fieldset><legend>การส่งรูปรถยนต์</legend>
            <app-field label="วิธีการส่งรูป" [model]="f" key="TypeSendImage" [options]="sendImageTypes" />
            @if (f['TypeSendImage'] === '1') {
              <app-field label="วันที่ให้เจ้าหน้าที่ติดต่อกลับ" [model]="f" key="SendImageDate" />
              <app-field label="ช่วงเวลา" [model]="f" key="ContactTime" [options]="contactTimes" />
            }
          </fieldset>
        }
        <app-field label="หมายเหตุ" [model]="f" key="RemarkText" type="textarea" />
        <label><input type="checkbox" name="IsAccept" [checked]="f['IsAccept'] === 'Y'" (change)="f['IsAccept'] = $any($event.target).checked ? 'Y' : 'N'" /> ยืนยันการพิสูจน์ทราบตัวตนลูกค้า</label>
        <button type="submit" [disabled]="submitting() || done()">{{ submitting() ? (jobType() === '2' ? 'กำลังสร้างใบเสนอเบี้ย' : 'กำลังสร้างใบคำขอ') : (jobType() === '2' ? 'สร้างใบข้อเสนอสินเชื่อรถยนต์' : 'สร้างใบคำขอเพื่อชำระเงิน!') }}</button>
      </form>
    } @else {
      <p>กำลังโหลด ...</p>
    }
  `,
})
export class BuyInsure implements OnInit {
  private readonly api = inject(ApiService);
  private readonly dialog = inject(DialogService);
  private readonly session = inject(SessionService);
  private readonly router = inject(Router);

  readonly jobType = input<string>('1');
  readonly carBrand = input<string>('');
  readonly carModel = input<string>('');
  readonly carYear_ = input<string>('', { alias: 'carYear' });
  readonly engineSize = input<string>('');
  readonly key = input<string>('');
  readonly quotationNo = input<string>();

  readonly form = signal<Obj | null>(null);
  readonly pkg = signal<Obj>({});
  readonly titles = signal<{ value: string; text: string }[]>([]);
  readonly occupations = signal<{ value: string; text: string }[]>([]);
  readonly provinces = signal<{ value: string; text: string }[]>([]);
  readonly benefits = signal<{ value: string; text: string }[]>([]);
  readonly carProvinces = signal<{ value: string; text: string }[]>([]);
  readonly districts = signal<{ value: string; text: string }[]>([]);
  readonly subDistricts = signal<{ value: string; text: string }[]>([]);
  readonly zipcodes = signal<{ value: string; text: string }[]>([]);
  readonly attached = signal<string[]>([]);
  readonly provLocked = signal(false);
  readonly cpMode = signal('1');
  readonly cpLoading = signal(false);
  readonly cpError = signal('');
  readonly cpDays = signal(0);
  readonly netTotal = signal(0);
  readonly submitting = signal(false);
  readonly done = signal(false);

  carBrandName = ''; carModelName = ''; carYear = ''; rateGroupName = '';
  private uploadKey = '';
  private cpReq = 0;
  private carProvRaw: { PrvId: number; PrvShort: string; PrvName: string; Region: string }[] = [];

  readonly plateTypes = [{ value: 'general', text: 'ทั่วไป' }];
  readonly contactTimes = [{ value: '08.30 - 11.00', text: '08.30 - 11.00' }, { value: '11.00 - 14.00', text: '11.00 - 14.00' }, { value: '14.00 - 17.00', text: '14.00 - 17.00' }];
  readonly sendImageTypes = [{ value: '1', text: 'ระบุวัน/เวลาที่สะดวกให้เจ้าหน้าที่ติดต่อกลับเพื่อนัดตรวจสภาพรถ' }, { value: '2', text: 'ส่งรูปผ่าน App Muang Thai Claim Di' }];

  async ngOnInit() {
    const [titles, occ, nat, prov, carProv, ben] = await Promise.all([
      this.api.get<string[]>('/Data/GetPrefix'),
      this.api.get<{ ID: string; Name: string }[]>('/Data/GetOccupation'),
      this.api.get<{ Code: string; Name: string }[]>('/Data/GetNationality'),
      this.api.get<string[]>('/Data/GetProvince'),
      this.api.get<{ PrvId: number; PrvShort: string; PrvName: string; Region: string }[]>('/Data/GetCarProvince'),
      this.api.get<{ ClientNo: string; BenefitName: string }[]>('/Data/GetBenefit'),
    ]);
    this.benefits.set(ben.map(b => ({ value: b.ClientNo, text: b.BenefitName })));
    void nat;
    this.titles.set(opt(titles));
    this.occupations.set(occ.map(o => ({ value: o.ID, text: o.Name })));
    this.provinces.set(opt(prov));
    this.carProvRaw = carProv;
    this.carProvinces.set(carProv.map(p => ({ value: p.PrvShort, text: p.PrvName })));

    const k = await this.api.get<{ InSession: boolean; Key: string }>('/CheckCar/BuyInsure_NewUploadKey');
    if (!this.session.check(k)) return;
    this.uploadKey = k.Key;

    const res = await this.api.post<BuyData>('/CheckCar/BuyInsure_GetData', {
      jobType: this.jobType(), carBrand: this.carBrand(), carModel: this.carModel(), carYrar: this.carYear_(),
      carYear: this.carYear_(), engineSize: this.engineSize(), id: this.key(), quotationNo: this.quotationNo(),
    });
    if (!this.session.check(res)) return;
    const f = res.Model;
    this.pkg.set(res.Package ?? {});
    this.carBrandName = res.CarBrandName; this.carModelName = res.CarModelName; this.carYear = res.CarYear; this.rateGroupName = res.RateGroupName;
    if (this.jobType() === '2') {
      const b = this.benefits().find(x => x.text.includes('เงินให้ใจ'));
      if (b) f['Beneficiaries'] = b.value;
    }
    this.form.set(f);
    this.updateProvLock();
    if (f['Cont_Province']) await this.loadDistricts();
    this.initCp();
    this.updateTotal();
  }

  private updateProvLock() {
    const f = this.form();
    const p = this.carProvRaw.find(x => x.PrvShort === f?.['RegisteredProvCd']);
    this.provLocked.set(!!f?.['IsEsanCampaign'] && p?.Region === 'ESAN');
  }

  // ---- ที่อยู่ ----
  async provinceChanged() { const f = this.form()!; f['Cont_District'] = f['Cont_SubDistrict'] = f['Cont_PostalCode'] = ''; this.subDistricts.set([]); this.zipcodes.set([]); await this.loadDistricts(); }
  private async loadDistricts() {
    const f = this.form()!;
    if (!f['Cont_Province']) return this.districts.set([]);
    this.districts.set(opt(await this.api.post<string[]>('/Data/GetDistrict', { province: f['Cont_Province'] })));
    if (f['Cont_District']) await this.loadSubDistricts();
  }
  async districtChanged() { const f = this.form()!; f['Cont_SubDistrict'] = f['Cont_PostalCode'] = ''; this.zipcodes.set([]); await this.loadSubDistricts(); }
  private async loadSubDistricts() {
    const f = this.form()!;
    this.subDistricts.set(opt(await this.api.post<string[]>('/Data/GetSubDistrict', { province: f['Cont_Province'], district: f['Cont_District'] })));
    if (f['Cont_SubDistrict']) await this.loadZip();
  }
  async subDistrictChanged() { const f = this.form()!; f['Cont_PostalCode'] = ''; await this.loadZip(); }
  private async loadZip() {
    const f = this.form()!;
    const z = await this.api.post<string[]>('/Data/GetZipcode', { province: f['Cont_Province'], district: f['Cont_District'], subdist: f['Cont_SubDistrict'] });
    this.zipcodes.set(opt(z.map(String)));
    if (z.length === 1) f['Cont_PostalCode'] = String(z[0]);
  }

  // ---- ระยะเวลาคุ้มครอง / พ.ร.บ. ----
  async effectiveChanged(v: string) {
    const f = this.form()!;
    f['EffectiveDt'] = v;
    f['ExpirationDt'] = await this.api.get<string>('/Data/GetExpirationDate', { date: v });
    if (f['BuyCompulsory'] && this.cpMode() === '1') { this.syncCp(); await this.requestCp(); } else this.refreshCp();
  }
  private syncCp() { const f = this.form()!; f['CPEffectiveDt'] = f['EffectiveDt'] ?? ''; f['CPExpirationDt'] = f['ExpirationDt'] ?? ''; }
  private initCp() {
    const f = this.form()!;
    if (!f['BuyCompulsory']) return;
    if (!f['CPEffectiveDt'] && !f['CPExpirationDt']) { this.cpMode.set('1'); this.syncCp(); }
    else this.cpMode.set(f['CPEffectiveDt'] === f['EffectiveDt'] && f['CPExpirationDt'] === f['ExpirationDt'] ? '1' : '2');
    void this.requestCp();
  }
  async toggleCompulsory(on: boolean) {
    const f = this.form()!;
    f['BuyCompulsory'] = on;
    if (!on) { f['CPEffectiveDt'] = f['CPExpirationDt'] = f['CPNetPrem'] = ''; this.cpError.set(''); this.cpDays.set(0); this.updateTotal(); return; }
    this.cpMode.set('1'); this.syncCp(); await this.requestCp();
  }
  async setCpMode(m: string) { this.cpMode.set(m); if (m === '1') this.syncCp(); await this.requestCp(); }
  async cpDateChanged(field: 'CPEffectiveDt' | 'CPExpirationDt', v: string) { this.form()![field] = v; await this.requestCp(); }

  /** กติกาวันคุ้มครอง พ.ร.บ. เหมือนเดิม: ห้ามย้อนหลัง, ล่วงหน้าไม่เกิน 6 เดือน, สิ้นสุดหลังเริ่ม และไม่เกิน 2 ปี */
  private cpDateError(): string {
    const f = this.form()!;
    if (!f['BuyCompulsory']) return '';
    const s = parseAppDate(f['CPEffectiveDt']), e = parseAppDate(f['CPExpirationDt']);
    if (!s || !e) return 'โปรดระบุวันเริ่ม/วันสิ้นสุดคุ้มครอง พ.ร.บ.';
    const today = new Date(); today.setHours(0, 0, 0, 0);
    if (s < today) return 'วันเริ่มคุ้มครอง พ.ร.บ. ห้ามย้อนหลัง';
    if (s > new Date(today.getFullYear(), today.getMonth() + 6, today.getDate())) return 'วันเริ่มคุ้มครอง พ.ร.บ. เลือกได้ล่วงหน้าสูงสุด 6 เดือน';
    if (e <= s) return 'วันสิ้นสุดคุ้มครอง พ.ร.บ. ต้องมากกว่าวันเริ่มต้น';
    if (e > new Date(s.getFullYear() + 2, s.getMonth(), s.getDate())) return 'วันสิ้นสุดคุ้มครอง พ.ร.บ. ต้องไม่เกิน 2 ปีนับจากวันเริ่มคุ้มครอง';
    return '';
  }
  private refreshCp() { const f = this.form()!; this.cpDays.set(coverageDays(f['CPEffectiveDt'], f['CPExpirationDt'])); }

  private async requestCp() {
    const f = this.form()!;
    if (!f['BuyCompulsory']) return;
    this.refreshCp();
    const err = this.cpDateError();
    if (err) { this.cpError.set(err); f['CPNetPrem'] = ''; this.updateTotal(); return; }
    const id = ++this.cpReq;
    this.cpLoading.set(true); this.cpError.set('');
    try {
      const res = await this.api.post<ApiResult & { CPNetPrem?: string }>('/CheckCar/BuyInsure_GetCompulsoryPremium', {
        vehicleCode: f['RateGroup'] || this.pkg()['VehicleCode'] || '', effectiveDt: f['CPEffectiveDt'], expirationDt: f['CPExpirationDt'],
      });
      if (id !== this.cpReq) return;
      if (this.session.check(res) && res.Action) { f['CPNetPrem'] = res['CPNetPrem' as keyof typeof res]; this.cpError.set(''); }
      else { this.cpError.set(res.Message || 'คำนวณเบี้ย พ.ร.บ. ไม่สำเร็จ'); f['CPNetPrem'] = ''; }
    } catch { if (id === this.cpReq) { this.cpError.set('ไม่สามารถคำนวณเบี้ย พ.ร.บ. ได้ในขณะนี้'); f['CPNetPrem'] = ''; } }
    finally { if (id === this.cpReq) { this.cpLoading.set(false); this.updateTotal(); } }
  }

  private updateTotal() {
    const f = this.form()!;
    const vol = parseFloat(this.pkg()['NetPremium']) || 0;
    const cp = f['BuyCompulsory'] ? (parseFloat(String(f['CPNetPrem'] ?? '').replace(/,/g, '')) || 0) : 0;
    f['NetPremTotal'] = vol + cp;
    this.netTotal.set(vol + cp);
  }

  // ---- ไฟล์แนบ ----
  async upload(ev: Event) {
    const input = ev.target as HTMLInputElement;
    const file = input.files?.[0];
    if (!file) return;
    const fd = new FormData();
    fd.append('method', 'Insert'); fd.append('key', this.uploadKey); fd.append('group', 'BuyInsure'); fd.append('Filedata', file);
    await this.api.post('/Data/FileUpload', fd);
    this.attached.update(a => [...a, file.name]);
    input.value = '';
  }

  // ---- ตรวจสอบและส่ง ----
  private validate(): string {
    const f = this.form()!, t = f['InsuredType'] as string;
    const empty = (v: unknown) => v === null || v === undefined || v === '';
    const person = t === '1' || t === '3';
    const rules: [boolean, string][] = [
      [empty(f['InsuredName']), 'โปรดระบุชื่อผู้ประกัน'],
      [person && empty(f['InsuredSurname']), 'โปรดระบุนามสกุลผู้ประกัน'],
      [empty(f['InsuredUniqueID']), t === '2' ? 'โปรดระบุเลขที่นิติบุคคล' : t === '3' ? 'โปรดระบุ Passport No' : 'โปรดระบุเลขบัตรประชาชน'],
      [empty(t), 'โปรดระบุประเภทผู้ประกัน'],
      [person && empty(f['BirthDt']), 'โปรดระบุวันเกิด'],
      [person && empty(f['OccupationID']), 'โปรดระบุอาชีพ'],
      [!empty(f['EmailAddr']) && !isEmail(f['EmailAddr']), 'โปรดระบุอีเมล์ในที่อยู่ตามทะเบียนบ้านให้ถูกต้อง'],
      [!isPhoneNumber(f['MobilePhoneNumber'], 10, false) || !isPhoneNumber(f['PhoneNumber'], 9, false), 'โปรดระบุเบอร์มือถือ/เบอร์บ้าน ในที่อยู่ตามทะเบียนบ้านให้ถูกต้อง'],
      [empty(f['Cont_HouseNo']), 'โปรดระบุเลขที่ในที่อยู่ปัจจุบัน'],
      [empty(f['Cont_Province']), 'โปรดระบุจังหวัดในที่อยู่ปัจจุบัน'],
      [empty(f['Cont_District']), 'โปรดระบุเขต/อำเภอในที่อยู่ปัจจุบัน'],
      [empty(f['Cont_SubDistrict']), 'โปรดระบุแขวง/ตำบลในที่อยู่ปัจจุบัน'],
      [empty(f['Cont_PostalCode']), 'โปรดระบุรหัสไปรษณีย์ในที่อยู่ปัจจุบัน'],
      [!isPhoneNumber(f['Cont_MobilePhone'], 10, true) || !isPhoneNumber(f['Cont_PhoneNumber'], 9, false), 'โปรดระบุเบอร์มือถือ/เบอร์บ้าน ในที่อยู่ปัจจุบันให้ถูกต้อง'],
      [!empty(f['Cont_EmailAddr']) && !isEmail(f['Cont_EmailAddr']), 'โปรดระบุอีเมล์ในที่อยู่ปัจจุบันให้ถูกต้อง'],
      [empty(this.carBrandName), 'โปรดระบุยี่ห้อรถ'], [empty(this.carModelName), 'โปรดระบุรุ่นรถ'],
      [empty(f['SeatingCapacity']), 'โปรดระบุจำนวนที่นั่ง'], [empty(f['ChassisSerialNumber']), 'โปรดระบุเลขตัวถัง'],
      [empty(f['Registration']), 'โปรดระบุเลขทะเบียน'], [empty(f['RegisteredProvCd']), 'โปรดระบุทะเบียนจังหวัด'],
      [empty(f['LicensePlateType']), 'โปรดระบุประเภททะเบียน'],
      [!empty(f['Driver1_Email']) && !isEmail(f['Driver1_Email']), 'โปรดระบุอีเมล์ในข้อมูลผู้ขับขี่ที่ 1 ให้ถูกต้อง'],
      [!isPhoneNumber(f['Driver1_MobilePhoneNumber'], 10, false) || !isPhoneNumber(f['Driver1_PhoneNumber'], 9, false), 'โปรดระบุเบอร์มือถือ/เบอร์บ้าน ในข้อมูลผู้ขับขี่ที่ 1 ให้ถูกต้อง'],
      [!empty(f['Driver2_Email']) && !isEmail(f['Driver2_Email']), 'โปรดระบุอีเมล์ในข้อมูลผู้ขับขี่ที่ 2 ให้ถูกต้อง'],
      [!isPhoneNumber(f['Driver2_MobilePhoneNumber'], 10, false) || !isPhoneNumber(f['Driver2_PhoneNumber'], 9, false), 'โปรดระบุเบอร์มือถือ/เบอร์บ้าน ในข้อมูลผู้ขับขี่ที่ 2 ให้ถูกต้อง'],
      [!isPhoneNumber(f['CarInspectionContract'], 10, false), 'โปรดระบุเบอร์โทรผู้ติดต่อให้ถูกต้อง'],
      [this.pkg()['CampaignCode'] === 'KB2PG' && this.attached().length === 0, 'โปรดแนบเอกสารสำเนาสมุดบัญชีเงินฝากธนาคาร'],
      [this.pkg()['ClassNo'] === 1 && this.jobType() !== '2' && empty(f['TypeSendImage']), 'โปรดระบุวิธีการส่งรูปรถยนต์'],
      [this.pkg()['ClassNo'] === 1 && this.jobType() !== '2' && f['TypeSendImage'] === '1' && empty(f['SendImageDate']), 'โปรดระบุวันที่เพื่อให้เจ้าหน้าที่ติดต่อกลับ'],
      [this.pkg()['ClassNo'] === 1 && this.jobType() !== '2' && f['TypeSendImage'] === '1' && empty(f['ContactTime']), 'โปรดระบุช่วงเวลาเพื่อให้เจ้าหน้าที่ติดต่อกลับ'],
      [f['IsAccept'] !== 'Y', 'กรุณาคลิกยืนยันการพิสูจน์ทราบตัวตนลูกค้า'],
      [!!f['BuyCompulsory'] && !!this.cpDateError(), this.cpDateError()],
      [!!f['BuyCompulsory'] && this.cpLoading(), 'ระบบกำลังคำนวณเบี้ย พ.ร.บ. กรุณารอสักครู่'],
      [!!f['BuyCompulsory'] && !!this.cpError(), this.cpError() || 'ยังไม่สามารถยืนยันเบี้ย พ.ร.บ. ได้ กรุณาคำนวณเบี้ยใหม่'],
    ];
    return rules.find(r => r[0])?.[1] ?? '';
  }

  async submit() {
    const f = this.form()!;
    const bad = this.validate();
    if (bad) return void this.dialog.warning(bad);
    if (f['BuyCompulsory']) {
      const ok = await this.dialog.confirm('ยืนยันเบี้ย พ.ร.บ.',
        `ภาคสมัครใจ ${f['EffectiveDt']} - ${f['ExpirationDt']}\nพ.ร.บ. ${f['CPEffectiveDt']} - ${f['CPExpirationDt']}\nเบี้ย พ.ร.บ. ${f['CPNetPrem']} บาท\nเบี้ยรวม ${this.netTotal()} บาท`);
      if (!ok) return;
    }
    const model = { ...f };
    if (!model['BuyCompulsory']) { model['CPEffectiveDt'] = ''; model['CPExpirationDt'] = ''; }
    this.submitting.set(true);
    try {
      const res = await this.api.post<ApiResult & { PolOrderKey?: string }>('/CheckCar/BuyInsure_Submit', {
        model, uploadKey: this.uploadKey, carBrand: this.carBrandName, carModel: this.carModelName, carYear: this.carYear,
        engineSize: this.engineSize(), id: this.key(),
      });
      if (!this.session.check(res)) return;
      if (res.Action) {
        this.done.set(true);
        await this.dialog.success(this.jobType() === '2' ? 'สร้างใบเสนอเบี้ยเรียบร้อยแล้ว' : 'สร้างใบคำขอเรียบร้อยแล้ว');
        await this.router.navigateByUrl(this.jobType() === '2' ? '/report-order/k-car' : '/order');
      } else await this.dialog.error(res.Message === 'err1' ? 'โปรดติดต่อผู้ดูแลระบบหรือเจ้าหน้าที่' : (res.Message ?? 'สร้างรายการไม่สำเร็จ'));
    } finally { this.submitting.set(false); }
  }
}
