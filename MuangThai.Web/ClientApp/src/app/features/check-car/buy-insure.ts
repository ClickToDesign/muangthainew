// @ts-nocheck
/* สร้างจาก Content/js/app.js (controller BuyInsure) */
import { CommonModule } from '@angular/common';
import { ChangeDetectionStrategy, Component, DoCheck, inject, input, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ThaiDatepicker } from '../../shared/thai-datepicker';
import { Router } from '@angular/router';
import { AuthService } from '../../core/auth.service';
import { FilterService, LegacyHttp, LegacyPageService } from '../../core/legacy';

const EMPTY_FORM: Record<string, any> = {};

/**
 * หน้า "สร้างใบคำขอเพื่อชำระเงิน" — โครงและ logic เดียวกับ Views/CheckCar/BuyInsure.cshtml และ controller BuyInsure ใน Content/js/app.js
 * (แปลงจาก AngularJS แบบตรงตัว: $scope.X -> this.X; ใช้ shim ใน core/legacy.ts แทน $http/pageService)
 */
@Component({
  selector: 'app-buy-insure',
  imports: [CommonModule, FormsModule, ThaiDatepicker],
  templateUrl: './buy-insure.html',
  changeDetection: ChangeDetectionStrategy.Default,   // ฟิลด์ธรรมดาแบบ AngularJS (Angular 22 ตั้งค่าเริ่มต้นเป็น OnPush)
})
export class BuyInsure implements OnInit, DoCheck {
  [key: string]: any;
  protected readonly auth = inject(AuthService);
  readonly $http = inject(LegacyHttp);
  readonly pageService = inject(LegacyPageService);
  readonly filterService = inject(FilterService);
  private readonly router = inject(Router);

  readonly jobType = input<string>('1');
  readonly carBrand = input<string>('');
  readonly carModel = input<string>('');
  readonly carYear_ = input<string>('', { alias: 'carYear' });
  readonly engineSize = input<string>('');
  readonly key = input<string>('');
  readonly quotationNo = input<string>();

  tab = 1;
  routeParams: any = {};
  Form: any;
  get f(): any { return this.Form ?? EMPTY_FORM; }
  private lastBuyCompulsory: any;

  ngOnInit() {
    this.routeParams = {
      jobType: this.jobType(), carBrand: this.carBrand(), carModel: this.carModel(), carYear: this.carYear_(),
      engineSize: this.engineSize(), key: this.key(), quotationNo: this.quotationNo(),
    };
    this.init();
  }

  /** แทน $scope.$watch('Form.BuyCompulsory') */
  ngDoCheck() {
    const v = this.Form?.BuyCompulsory;
    if (this.watchBuyCompulsory && v !== this.lastBuyCompulsory) { const old = this.lastBuyCompulsory; this.lastBuyCompulsory = v; this.watchBuyCompulsory(v, old); }
  }

  copy(x: any) { return JSON.parse(JSON.stringify(x)); }

  /** แทน jQuery ($) เท่าที่ controller เดิมใช้: .val() .css() .datepicker() .modal('show'|'hide') */
  $j(sel: string): any {
    const el = () => document.querySelector(sel) as HTMLElement | null;
    const stub: any = {
      length: 0, val: () => '', css: () => stub, datepicker: () => stub,
      modal: (cmd: string) => {
        const m = el(); if (!m) return stub;
        if (cmd === 'show') { m.style.display = 'block'; m.classList.add('in'); document.body.classList.add('modal-open'); }
        else { m.style.display = 'none'; m.classList.remove('in'); document.body.classList.remove('modal-open'); }
        return stub;
      },
    };
    return stub;
  }
  closeModal(id: string) { this.$j('#' + id).modal('hide'); }

  onFileSelected(ev: Event) {
    const input = ev.target as HTMLInputElement;
    const file = input.files?.[0];
    if (!file) return;
    const ext = file.name.split('.').pop()!.toLowerCase();
    if (!['pdf', 'jpg', 'png'].includes(ext)) { this.pageService.alertWarning('โปรดเลือกชนิดไฟล์ .pdf, .jpg, .png เท่านั้น'); input.value = ''; return; }
    if (file.size > 5 * 1024 * 1024) { this.pageService.alertWarning('ขนาดไฟล์ต้องไม่เกิน 5 MB'); input.value = ''; return; }
    const fd = new FormData();
    fd.append('method', 'Insert'); fd.append('key', this.UploadKey); fd.append('group', ''); fd.append('Filedata', file);
    this.$http.postForm('Data/FileUpload', fd).success(() => { input.value = ''; this.getFileAttach(); });
  }

  checkKeyDown(evt: KeyboardEvent, allowedEng: boolean, allowedThai: boolean, allowedNum: boolean) { return true; }

  init() {
window.scrollTo(0, 0);

this.JobType = '';
this.TextBuy = this.routeParams.jobType === '2' ? 'สร้างใบข้อเสนอสินเชื่อรถยนต์' : 'สร้างใบคำขอเพื่อชำระเงิน!';
this.TextBuyAction = this.TextBuy;
this.BtnLoginText = 'เข้าสู่ระบบ';
this.BtnRegisText = 'สมัครสมาชิก';
this.QuotationNo = this.routeParams.quotationNo;
this.InsuredTitleType = '1';
this.BtnSaveHide = false;
this.CarBrandName = this.routeParams.CarBrand;
this.CarModelName = this.routeParams.CarModel;
this.CarYear = this.routeParams.CarYear;
this.$http.get('CheckCar/BuyInsure_NewUploadKey').success((r) => { this.UploadKey = r.Key; });
this.FileAttach = [];
this.BenefitList = [];
this.IsRegisteredProvLocked = false;
this.CPCoverageMode = '1';
this.CPCoverageDays = 0;
this.VoluntaryCoverageDays = 0;
this.VoluntaryCoverageLabel = '';
this.IsCPPremiumPending = false;
this.IsCPPremiumLoading = false;
this.IsCPPremiumReady = false;
this.CPPremiumError = '';
this.CPDateError = '';
this.CPConfirmSnapshot = null;
this.cpPremiumRequestId = 0;
this.$http.get("../Data/GetPrefix").success((data) => { this.PrefixList = data; });
this.$http.get("../Data/GetOccupation").success((data) => { this.OccupationList = data; });
this.$http.get("../Data/GetNationality").success((data) => { this.NationalityList = data; });
this.$http.get("../Data/GetProvince").success((data) => { this.ProvinceList = data; });
this.$http.get("../Data/GetCarProvince").success((data) => {
    this.CarProvinceList = data;
    this.applyRegisteredProvFromCarProv();
});
this.Filter = this.filterService.getData();
this.DistrictList = [];
this.SubDistrictList = [];
this.PostalCodeList = [];
this.ContDistrictList = [];
this.ContSubDistrictList = [];
this.ContPostalCodeList = [];
this.WorkDistrictList = [];
this.WorkSubDistrictList = [];
this.WorkPostalCodeList = [];
this.BeneficiariesList = [];
this.hideMorningContactTime = false;
this.Driver1DistrictList = [];
this.Driver1SubDistrictList = [];
this.Driver1PostalCodeList = [];
this.Driver2DistrictList = [];
this.Driver2SubDistrictList = [];
this.Driver2PostalCodeList = [];
this.watchBuyCompulsory = (newVal, oldVal) => {
    if (!this.Form || newVal === oldVal) { return; }
    if (newVal) {
        this.CPCoverageMode = '1';
        this.syncCpDatesFromVoluntary();
        this.requestCpPremium();
    }
    else {
        this.CPCoverageMode = '1';
        this.clearCpCoverageDates();
    }
};
this.$http.get("../Data/GetBenefit").success((data) => {
    this.BenefitList = data;
    let dataBenefit = this.BenefitList.filter((el) => { return el.BenefitName.indexOf('เงินให้ใจ') >= 0; });    
if (this.routeParams.quotationNo !== undefined) {
    this.JobType = this.routeParams.jobType;
    this.$http.call({
        method: "post",
        url: "../CheckCar/BuyInsure_GetData",
        data: {
            jobType: this.routeParams.jobType,
            carBrand: this.routeParams.carBrand,
            carModel: this.routeParams.carModel,
            carYear: this.routeParams.carYear,
            engineSize: this.routeParams.engineSize,
            id: this.routeParams.key,
            quotationNo: this.routeParams.quotationNo
        }
    }).success((data) => {
            if (this.pageService.checkInSession(data)) {
                this.Form = data.Model;
                this.Form.SaleType = this.Filter.SaleType || '';
                if (this.JobType === '2') {
                    let dataBenefit = this.BenefitList.filter((el) => { return el.BenefitName.indexOf('เงินให้ใจ') >= 0; });
                    if (dataBenefit.length > 0) {
                        this.Form.Beneficiaries = dataBenefit[0].ClientNo;
                    }
                }
                this.Package = data.Package;
                this.IsAgent = data.IsAgent;
                this.CarBrandName = data.CarBrandName;
                this.CarModelName = data.CarModelName;
                this.CarYear = data.CarYear;
                this.RateGroupName = data.RateGroupName;
                this.applyRegisteredProvFromCarProv();
                this.refreshSendImageDatePicker();
                this.initCpCoverageFromForm();
            }
        });
}
else {
    this.JobType = this.Filter.JobType;
    this.CarBrandName = this.Filter.CarBrandName;
    this.CarModelName = this.Filter.CarModelName;
    this.CarYear = this.Filter.CarYear;
    this.$http.call({
        method: "post",
        url: "../CheckCar/BuyInsure_GetData",
        data: {
            jobType: this.routeParams.jobType,
            carBrand: this.routeParams.carBrand,
            carModel: this.routeParams.carModel,
            carYear: this.routeParams.carYear,
            engineSize: this.routeParams.engineSize,
            id: this.routeParams.key,
            quotationNo: this.routeParams.quotationNo
        }
    }).success((data) => {
            if (this.pageService.checkInSession(data)) {
                this.Form = data.Model;
                this.Form.SaleType = this.Filter.SaleType || '';
                if (this.JobType === '2') {
                    let dataBenefit = this.BenefitList.filter((el) => { return el.BenefitName.indexOf('เงินให้ใจ') >= 0; });
                    if (dataBenefit.length > 0) {
                        this.Form.Beneficiaries = dataBenefit[0].ClientNo;
                    }
                }
                this.Package = data.Package;
                this.IsAgent = data.IsAgent;
                this.RateGroupName = data.RateGroupName;
                this.applyRegisteredProvFromCarProv();
                this.refreshSendImageDatePicker();
                this.initCpCoverageFromForm();
            }
        });
    }
});
  }

  formatCoverageDaysLabel(days) {

    let n = parseInt(days, 10) || 0;
    if (n <= 0) { return '0 วัน'; }
    let years = Math.round(n / 365);
    if (years >= 1 && Math.abs(n - (years * 365)) <= 1) {
        return n + ' วัน (' + years + ' ปี)';
    }
    return n + ' วัน';

  }

  isNumber(val) {

    return !isNaN(parseFloat(val.replace(',', '')));

  }

  updateRegisteredProvLock() {

    this.IsRegisteredProvLocked = false;
    if (!this.Form || !this.CarProvinceList || !this.Form.IsEsanCampaign || !this.Form.RegisteredProvCd) {
        return;
    }
    let res = this.CarProvinceList.filter((el) => { return (el.PrvShort === this.Form.RegisteredProvCd); });
    if (res.length > 0 && res[0].Region === 'ESAN') {
        this.IsRegisteredProvLocked = true;
    }

  }

  applyRegisteredProvFromCarProv() {

    if (!this.Form || !this.CarProvinceList) {
        return;
    }
    if ((!this.Form.RegisteredProvCd || this.Form.RegisteredProvCd === '') && this.Filter && this.Filter.CarProv) {
        let match = this.CarProvinceList.filter((el) => { return (String(el.PrvId) === String(this.Filter.CarProv)); });
        if (match.length > 0) {
            this.Form.RegisteredProvCd = match[0].PrvShort;
            this.Form.PrvId = match[0].PrvId;
        }
    }
    this.updateRegisteredProvLock();

  }

  getVoluntaryNetPrem() {

    if (this.Package && this.Package.NetPremium != null) {
        return parseFloat(this.Package.NetPremium) || 0;
    }
    return 0;

  }

  updateNetPremTotal() {

    if (!this.Form) { return; }
    if (!this.Form.BuyCompulsory) {
        this.Form.NetPremTotal = this.getVoluntaryNetPrem();
        return;
    }
    let cp = parseFloat(String(this.Form.CPNetPrem || '').replace(/,/g, '')) || 0;
    this.Form.NetPremTotal = this.getVoluntaryNetPrem() + cp;

  }

  refreshCpPremiumFlags() {

    if (!this.Form || !this.Form.BuyCompulsory) {
        this.IsCPPremiumPending = false;
        return;
    }
    this.IsCPPremiumPending = this.IsCPPremiumLoading || !!this.CPDateError || !this.IsCPPremiumReady || !!this.CPPremiumError;

  }

  clearCpCoverageDates() {

    if (!this.Form) { return; }
    this.Form.CPEffectiveDt = '';
    this.Form.CPExpirationDt = '';
    this.Form.CPNetPrem = '';
    this.CPCoverageDays = 0;
    this.IsCPPremiumPending = false;
    this.IsCPPremiumLoading = false;
    this.IsCPPremiumReady = false;
    this.CPPremiumError = '';
    this.CPDateError = '';
    this.updateNetPremTotal();

  }

  syncCpDatesFromVoluntary() {

    if (!this.Form) { return; }
    this.Form.CPEffectiveDt = this.Form.EffectiveDt || '';
    this.Form.CPExpirationDt = this.Form.ExpirationDt || '';

  }

  isCpSameAsVoluntary() {

    if (!this.Form) { return true; }
    let cpEff = this.pageService.parseAppDate(this.Form.CPEffectiveDt);
    let cpExp = this.pageService.parseAppDate(this.Form.CPExpirationDt);
    let volEff = this.pageService.parseAppDate(this.Form.EffectiveDt);
    let volExp = this.pageService.parseAppDate(this.Form.ExpirationDt);
    if (!cpEff || !cpExp || !volEff || !volExp) {
        return (this.Form.CPEffectiveDt || '') === (this.Form.EffectiveDt || '') &&
            (this.Form.CPExpirationDt || '') === (this.Form.ExpirationDt || '');
    }
    return cpEff.getTime() === volEff.getTime() && cpExp.getTime() === volExp.getTime();

  }

  refreshCpCoverageState() {

    if (!this.Form || !this.Form.BuyCompulsory) {
        this.CPCoverageDays = 0;
        this.CPDateError = '';
        this.refreshCpPremiumFlags();
        return;
    }
    this.CPCoverageDays = this.pageService.getCoverageDays(this.Form.CPEffectiveDt, this.Form.CPExpirationDt);
    this.CPDateError = this.getCpCoverageDateError();
    this.refreshCpPremiumFlags();

  }

  requestCpPremium() {

    if (!this.Form || !this.Form.BuyCompulsory) { return; }
    this.refreshCpCoverageState();
    if (this.CPDateError) {
        this.IsCPPremiumReady = false;
        this.CPPremiumError = this.CPDateError;
        this.Form.CPNetPrem = '';
        this.updateNetPremTotal();
        this.refreshCpPremiumFlags();
        return;
    }
    let reqId = ++this.cpPremiumRequestId;
    this.IsCPPremiumLoading = true;
    this.IsCPPremiumReady = false;
    this.CPPremiumError = '';
    this.refreshCpPremiumFlags();
    let vehicleCode = this.Form.RateGroup || (this.Package && this.Package.VehicleCode) || '';
    this.$http.call({
        method: "post",
        url: "../CheckCar/BuyInsure_GetCompulsoryPremium",
        data: {
            vehicleCode: vehicleCode,
            effectiveDt: this.Form.CPEffectiveDt,
            expirationDt: this.Form.CPExpirationDt
        }
    }).success((data) => {
        if (reqId !== this.cpPremiumRequestId) { return; }
        this.IsCPPremiumLoading = false;
        if (this.pageService.checkInSession(data) && data.Action) {
            this.Form.CPNetPrem = data.CPNetPrem;
            this.IsCPPremiumReady = true;
            this.CPPremiumError = '';
            this.updateNetPremTotal();
        }
        else {
            this.IsCPPremiumReady = false;
            this.CPPremiumError = (data && data.Message) ? data.Message : "คำนวณเบี้ย พ.ร.บ. ไม่สำเร็จ";
            this.Form.CPNetPrem = '';
            this.updateNetPremTotal();
            this.pageService.alertWarning(this.CPPremiumError);
        }
        this.refreshCpPremiumFlags();
    }).error(() => {
        if (reqId !== this.cpPremiumRequestId) { return; }
        this.IsCPPremiumLoading = false;
        this.IsCPPremiumReady = false;
        this.CPPremiumError = "ไม่สามารถคำนวณเบี้ย พ.ร.บ. ได้ในขณะนี้";
        this.Form.CPNetPrem = '';
        this.updateNetPremTotal();
        this.refreshCpPremiumFlags();
        this.pageService.alertWarning(this.CPPremiumError);
    });

  }

  getCpCoverageDateError() {

    if (!this.Form || !this.Form.BuyCompulsory) { return ''; }
    let startDt = this.pageService.parseAppDate(this.Form.CPEffectiveDt);
    let endDt = this.pageService.parseAppDate(this.Form.CPExpirationDt);
    if (!startDt || !endDt) {
        return 'โปรดระบุวันเริ่ม/วันสิ้นสุดคุ้มครอง พ.ร.บ.';
    }
    let today = new Date();
    today.setHours(0, 0, 0, 0);
    let maxStart = new Date(today.getFullYear(), today.getMonth() + 6, today.getDate());
    if (startDt < today) {
        return 'วันเริ่มคุ้มครอง พ.ร.บ. ห้ามย้อนหลัง';
    }
    if (startDt > maxStart) {
        return 'วันเริ่มคุ้มครอง พ.ร.บ. เลือกได้ล่วงหน้าสูงสุด 6 เดือน';
    }
    if (endDt <= startDt) {
        return 'วันสิ้นสุดคุ้มครอง พ.ร.บ. ต้องมากกว่าวันเริ่มต้น';
    }
    let maxEnd = new Date(startDt.getFullYear() + 2, startDt.getMonth(), startDt.getDate());
    if (endDt > maxEnd) {
        return 'วันสิ้นสุดคุ้มครอง พ.ร.บ. ต้องไม่เกิน 2 ปีนับจากวันเริ่มคุ้มครอง';
    }
    return '';

  }

  initCpDatePickers() {

    setTimeout(() => {
        let $eff = this.$j('.datepicker-cpeffdate');
        let $exp = this.$j('.datepicker-cpexpdate');
        if ($eff.length === 0) { return; }
        try { $eff.datepicker('destroy'); } catch (e1) { }
        try { $exp.datepicker('destroy'); } catch (e2) { }
        let common = {
            dateFormat: 'dd/mm/yy',
            isBuddhist: true,
            changeMonth: true,
            changeYear: true,
            dayNamesMin: ['อา.', 'จ.', 'อ.', 'พ.', 'พฤ.', 'ศ.', 'ส.'],
            monthNames: ['มกราคม', 'กุมภาพันธ์', 'มีนาคม', 'เมษายน', 'พฤษภาคม', 'มิถุนายน', 'กรกฎาคม', 'สิงหาคม', 'กันยายน', 'ตุลาคม', 'พฤศจิกายน', 'ธันวาคม'],
            monthNamesShort: ['ม.ค.', 'ก.พ.', 'มี.ค.', 'เม.ย.', 'พ.ค.', 'มิ.ย.', 'ก.ค.', 'ส.ค.', 'ก.ย.', 'ต.ค.', 'พ.ย.', 'ธ.ค.'],
            beforeShow: () => {
                setTimeout(() => { this.$j('.ui-datepicker').css('z-index', 99990); }, 0);
            }
        };
        $eff.datepicker(Object.assign({}, common, {
            minDate: 0,
            maxDate: '+6m',
            onSelect: (dateText) => {
                (() => {
                    this.Form.CPEffectiveDt = dateText;
                    this.Form_CPEffectiveDt_Change();
                });
            }
        }));
        let startDt = this.pageService.parseAppDate(this.Form.CPEffectiveDt);
        let minExp = startDt ? new Date(startDt.getFullYear(), startDt.getMonth(), startDt.getDate() + 1) : 1;
        let maxExp = startDt ? new Date(startDt.getFullYear() + 2, startDt.getMonth(), startDt.getDate()) : '+2y';
        $exp.datepicker(Object.assign({}, common, {
            minDate: minExp,
            maxDate: maxExp,
            onSelect: (dateText) => {
                (() => {
                    this.Form.CPExpirationDt = dateText;
                    this.Form_CPExpirationDt_Change();
                });
            }
        }));
    }, 0);

  }

  initCpCoverageFromForm() {

    if (!this.Form) { return; }
    if (!this.Form.BuyCompulsory) {
        this.CPCoverageMode = '1';
        this.clearCpCoverageDates();
        return;
    }
    if (!this.Form.CPEffectiveDt && !this.Form.CPExpirationDt) {
        this.CPCoverageMode = '1';
        this.syncCpDatesFromVoluntary();
    }
    else if (this.isCpSameAsVoluntary()) {
        this.CPCoverageMode = '1';
    }
    else {
        this.CPCoverageMode = '2';
        this.initCpDatePickers();
    }
    this.requestCpPremium();

  }

  setLoginForm() {

    this.Login = { Email: '', Password: '' };

  }

  setRegisForm() {

    this.Regis = { FullName: '', Email: '', Password: '', ConfPassword: '' };

  }

  Form_EffectiveDt_Change() {

    this.$http.get("../Data/GetExpirationDate?date=" + this.Form.EffectiveDt).success((data) => {
        this.Form.ExpirationDt = data;
        if (this.Form.BuyCompulsory && this.CPCoverageMode === '1') {
            this.syncCpDatesFromVoluntary();
            this.requestCpPremium();
        }
        else {
            this.refreshCpCoverageState();
        }
    });

  }

  Form_CPCoverageModeChange(mode) {

    if (!this.Form || !this.Form.BuyCompulsory) { return; }
    this.CPCoverageMode = mode || this.CPCoverageMode;
    if (this.CPCoverageMode === '1') {
        this.syncCpDatesFromVoluntary();
    }
    else {
        if (!this.Form.CPEffectiveDt || !this.Form.CPExpirationDt) {
            this.syncCpDatesFromVoluntary();
        }
        this.initCpDatePickers();
    }
    this.requestCpPremium();

  }

  Form_CPEffectiveDt_Change() {

    let startDt = this.pageService.parseAppDate(this.Form.CPEffectiveDt);
    let endDt = this.pageService.parseAppDate(this.Form.CPExpirationDt);
    if (startDt) {
        let maxEnd = new Date(startDt.getFullYear() + 2, startDt.getMonth(), startDt.getDate());
        if (!endDt || endDt <= startDt || endDt > maxEnd) {
            this.$http.get("../Data/GetExpirationDate?date=" + this.Form.CPEffectiveDt).success((data) => {
                this.Form.CPExpirationDt = data;
                this.initCpDatePickers();
                this.requestCpPremium();
            });
            return;
        }
    }
    this.initCpDatePickers();
    this.requestCpPremium();

  }

  Form_CPExpirationDt_Change() {

    this.requestCpPremium();

  }

  Form_InsuredTitleChange() {

    let res = this.pageService.titlePersonData.filter((el) => { return el === this.Form.InsuredTitle; });
    this.InsuredTitleType = res.length.toString();
    if ((this.InsuredTitleType === '0' && this.Form.InsuredType !== '2') || (this.InsuredTitleType === '1' && this.Form.InsuredType === '2')) { this.Form.InsuredType = ''; }

  }

  Form_NationalityIDChange() {

    this.Form.NationalityName = '';
    if (this.Form.NationalityID !== '') {
        let res = this.NationalityList.filter((el) => { return (el.Code === this.Form.NationalityID); });
        if (res.length > 0) {
            this.Form.NationalityName = res[0].Name;
        }
    }

  }

  Form_OccupationIDChange() {

    this.Form.OccupationName = '';
    this.Form.OccupationDesc = '';
    if (this.Form.OccupationID !== '') {
        let res = this.OccupationList.filter((el) => { return (el.ID === this.Form.OccupationID); });
        if (res.length > 0) {
            this.Form.OccupationName = res[0].Name;
            this.Form.OccupationDesc = res[0].Desc;
        }
    }

  }

  Form_BirthDtChange() {

    let age = '';
    if (this.pageService.isDateFormat(this.Form.BirthDt)) {
        let birthArr = this.Form.BirthDt.split("/");
        let birthday = new Date(parseInt(birthArr[2]) - 543, parseInt(birthArr[1] - 1), parseInt(birthArr[0]));
        age = this.pageService.getAge(birthday, new Date()).years;
    }
    this.Form.Age = age;

  }

  Form_Driver1_OccupationIDChange() {

    this.Form.Driver1_OccupationName = '';
    if (this.Form.Driver1_OccupationID !== '') {
        let res = this.OccupationList.filter((el) => { return (el.ID === this.Form.Driver1_OccupationID); });
        if (res.length > 0) {
            this.Form.Driver1_OccupationName = res[0].Name;
        }
    }

  }

  Form_Driver1BirthDtChange() {

    let age = '';
    if (this.pageService.isDateFormat(this.Form.Driver1_BirthDt)) {
        let birthArr = this.Form.Driver1_BirthDt.split("/");
        let birthday = new Date(parseInt(birthArr[2]) - 543, parseInt(birthArr[1] - 1), parseInt(birthArr[0]));
        age = this.pageService.getAge(birthday, new Date()).years;
    }
    this.Form.Driver1_Age = age;

  }

  Form_Driver2_OccupationIDChange() {

    this.Form.Driver2_OccupationName = '';
    if (this.Form.Driver2_OccupationID !== '') {
        let res = this.OccupationList.filter((el) => { return (el.ID === this.Form.Driver2_OccupationID); });
        if (res.length > 0) {
            this.Form.Driver2_OccupationName = res[0].Name;
        }
    }

  }

  Form_Driver2BirthDtChange() {

    let age = '';
    if (this.pageService.isDateFormat(this.Form.Driver2_BirthDt)) {
        let birthArr = this.Form.Driver1_BirthDt.split("/");
        let birthday = new Date(parseInt(birthArr[2]) - 543, parseInt(birthArr[1] - 1), parseInt(birthArr[0]));
        age = this.pageService.getAge(birthday, new Date()).years;
    }
    this.Form.Driver2_Age = age;

  }

  chbCopyAddressChange() {

    if (this.chbCopyAddress === true) {
        this.Form.Cont_HouseNo = this.Form.HouseNo;
        this.Form.Cont_VillageName = this.Form.VillageName;
        this.Form.Cont_VillageNo = this.Form.VillageNo;
        this.Form.Cont_Lane = this.Form.Lane;
        this.Form.Cont_Road = this.Form.Road;
        this.Form.Cont_SubDistrict = this.Form.SubDistrict;
        this.Form.Cont_District = this.Form.District;
        this.Form.Cont_Province = this.Form.Province;
        this.Form.Cont_PostalCode = this.Form.PostalCode;
        this.Form.Cont_MobilePhone = this.Form.MobilePhoneNumber;
        this.Form.Cont_PhoneNumber = this.Form.PhoneNumber;
        this.Form.Cont_OfficePhone = this.Form.OfficePhoneNumber;
        this.Form.Cont_EmailAddr = this.Form.EmailAddr;
        this.formGetContDistrict();
        this.formGetContSubDistrict();
        this.formGetContZipcode();
    }
    else {
        this.Form.Cont_HouseNo = '';
        this.Form.Cont_VillageName = '';
        this.Form.Cont_VillageNo = '';
        this.Form.Cont_Lane = '';
        this.Form.Cont_Road = '';
        this.Form.Cont_SubDistrict = '';
        this.Form.Cont_District = '';
        this.Form.Cont_Province = '';
        this.Form.Cont_PostalCode = '';
        this.Form.Cont_MobilePhone = '';
        this.Form.Cont_PhoneNumber = '';
        this.Form.Cont_OfficePhone = '';
        this.Form.Cont_EmailAddr = '';
        this.DistrictList = [];
        this.SubDistrictList = [];
        this.PostalCodeList = [];
    }

  }

  Form_Province_Change() {

    this.Form.District = '';
    this.DistrictList = [];
    this.Form.SubDistrict = '';
    this.SubDistrictList = [];
    this.Form.PostalCode = '';
    this.PostalCodeList = [];
    this.$http.call({
        method: "post",
        url: "../Data/GetDistrict",
        data: { province: this.Form.Province }
    }).success((data, status) => {
        this.DistrictList = data;
    });

  }

  Form_District_Change() {

    this.Form.SubDistrict = '';
    this.SubDistrictList = [];
    this.Form.PostalCode = '';
    this.PostalCodeList = [];
    if (this.Form.District !== '') {
        this.$http.call({
            method: "post",
            url: "../Data/GetSubDistrict",
            data: { province: this.Form.Province, district: this.Form.District }
        }).success((data, status) => {
            this.SubDistrictList = data;
        });
    }

  }

  Form_SubDistrict_Change() {

    this.Form.PostalCode = '';
    this.PostalCodeList = [];
    if (this.Form.SubDistrict !== '') {
        this.$http.call({
            method: "post",
            url: "../Data/GetZipcode",
            data: { province: this.Form.Province, district: this.Form.District, subdist: this.Form.SubDistrict }
        }).success((data, status) => {
            this.PostalCodeList = data;
            if (data.length === 1) {
                this.Form.PostalCode = data[0];
            }
        });
    }

  }

  Form_ContProvince_Change() {

    this.Form.Cont_District = '';
    this.ContDistrictList = [];
    this.Form.Cont_SubDistrict = '';
    this.ContSubDistrictList = [];
    this.Form.Cont_PostalCode = '';
    this.ContPostalCodeList = [];
    this.formGetContDistrict();

  }

  formGetContDistrict() {

    if (this.Form.Cont_Province !== '') {
        this.$http.call({
            method: "post",
            url: "../Data/GetDistrict",
            data: { province: this.Form.Cont_Province }
        }).success((data, status) => {
            this.ContDistrictList = data;
        });
    }

  }

  Form_ContDistrict_Change() {

    this.Form.Cont_SubDistrict = '';
    this.ContSubDistrictList = [];
    this.Form.Cont_PostalCode = '';
    this.ContPostalCodeList = [];
    this.formGetContSubDistrict();

  }

  formGetContSubDistrict() {

    if (this.Form.Cont_District !== '') {
        this.$http.call({
            method: "post",
            url: "../Data/GetSubDistrict",
            data: { province: this.Form.Cont_Province, district: this.Form.Cont_District }
        }).success((data, status) => {
            this.ContSubDistrictList = data;
        });
    }

  }

  Form_ContSubDistrict_Change() {

    this.Form.Cont_PostalCode = '';
    this.ContPostalCodeList = [];
    this.formGetContZipcode();

  }

  formGetContZipcode() {

    if (this.Form.Cont_SubDistrict !== '') {
        this.$http.call({
            method: "post",
            url: "../Data/GetZipcode",
            data: { province: this.Form.Cont_Province, district: this.Form.Cont_District, subdist: this.Form.Cont_SubDistrict }
        }).success((data, status) => {
            this.ContPostalCodeList = data;
            if (data.length === 1) {
                this.Form.Cont_PostalCode = data[0];
            }
        });
    }

  }

  Form_WorkProvince_Change() {

    this.Form.Work_District = '';
    this.WorkDistrictList = [];
    this.Form.Work_SubDistrict = '';
    this.WorkSubDistrictList = [];
    this.Form.Work_PostalCode = '';
    this.WorkPostalCodeList = [];
    if (this.Form.Work_Province !== '') {
        this.$http.call({
            method: "post",
            url: "../Data/GetDistrict",
            data: { province: this.Form.Work_Province }
        }).success((data, status) => {
            this.WorkDistrictList = data;
        });
    }

  }

  Form_WorkDistrict_Change() {

    this.Form.Work_SubDistrict = '';
    this.WorkSubDistrictList = [];
    this.Form.Work_PostalCode = '';
    this.WorkPostalCodeList = [];
    if (this.Form.Work_District !== '') {
        this.$http.call({
            method: "post",
            url: "../Data/GetSubDistrict",
            data: { province: this.Form.Work_Province, district: this.Form.Work_District }
        }).success((data, status) => {
            this.WorkSubDistrictList = data;
        });
    }

  }

  Form_WorkSubDistrict_Change() {

    this.Form.Work_PostalCode = '';
    this.WorkPostalCodeList = [];
    if (this.Form.Work_SubDistrict !== '') {
        this.$http.call({
            method: "post",
            url: "../Data/GetZipcode",
            data: { province: this.Form.Work_Province, district: this.Form.Work_District, subdist: this.Form.Work_SubDistrict }
        }).success((data, status) => {
            this.WorkPostalCodeList = data;
            if (data.length === 1) {
                this.Form.Work_PostalCode = data[0];
            }
        });
    }

  }

  Form_Registration_Blur() {

    if (this.Form.Registration !== '' && this.Form.Registration !== null) {
        this.$http.call({
            method: "post",
            url: "../Data/CheckCarRegistration",
            data: { license: this.Form.Registration }
        }).success((data, status) => {
            if (!data) {
                this.pageService.alertWarning("รูปแบบทะเบียนรถที่ถูกต้อง ควรเว้นวรรคตัวอย่างเช่น\n กก 8888, 1ก 8888, 1กก 8888 เป็นต้น");
            }
        });
    }

  }

  Form_RegisteredProvCd_Change() {

    this.Form.PrvId = 0;
    if (this.Form.RegisteredProvCd !== '') {
        let res = this.CarProvinceList.filter((el) => { return (el.PrvShort === this.Form.RegisteredProvCd); });
        if (res.length > 0) {
            this.Form.PrvId = res[0].PrvId;
        }
    }
    this.updateRegisteredProvLock();

  }

  Form_SendImageDate_Change() {

    this.hideMorningContactTime = false;
    if (this.Form.SendImageDate !== '') {
        let dateImg = this.Form.SendImageDate.split("/");
        if (dateImg.length === 3) {
            let transactionDate = (typeof window.getSendImageTransactionDate === 'function')
                ? window.getSendImageTransactionDate()
                : new Date();
            let firstSelectableDate = new Date(transactionDate.getTime());
            firstSelectableDate.setHours(0, 0, 0, 0);
            firstSelectableDate.setDate(firstSelectableDate.getDate() + 1);
            let selectedDate = new Date(dateImg[1] + '/' + dateImg[0] + '/' + (parseInt(dateImg[2]) - 543));
            selectedDate.setHours(0, 0, 0, 0);
            if (selectedDate.getTime() === firstSelectableDate.getTime()) {
                this.hideMorningContactTime = true;
            }
        }
    }

  }

  Form_Driver1_Province_Change() {

    this.Form.Driver1_District = '';
    this.Driver1DistrictList = [];
    this.Form.Driver1_SubDistrict = '';
    this.Driver1SubDistrictList = [];
    this.Form.Driver1_PostalCode = '';
    this.Driver1PostalCodeList = [];
    if (this.Form.Driver1_Province !== '') {
        this.$http.call({
            method: "post",
            url: "../Data/GetDistrict",
            data: { province: this.Form.Driver1_Province }
        }).success((data, status) => {
            this.Driver1DistrictList = data;
        });
    }

  }

  Form_Driver1_District_Change() {

    this.Form.Driver1_SubDistrict = '';
    this.Driver1SubDistrictList = [];
    this.Form.Driver1_PostalCode = '';
    this.Driver1PostalCodeList = [];
    if (this.Form.Driver1_District !== '') {
        this.$http.call({
            method: "post",
            url: "../Data/GetSubDistrict",
            data: { province: this.Form.Driver1_Province, district: this.Form.Driver1_District }
        }).success((data, status) => {
            this.Driver1SubDistrictList = data;
        });
    }

  }

  Form_Driver1_SubDistrict_Change() {

    this.Form.Driver1_PostalCode = '';
    this.Driver1PostalCodeList = [];
    if (this.Form.Driver1_SubDistrict !== '') {
        this.$http.call({
            method: "post",
            url: "../Data/GetZipcode",
            data: { province: this.Form.Driver1_Province, district: this.Form.Driver1_District, subdist: this.Form.Driver1_SubDistrict }
        }).success((data, status) => {
            this.Driver1PostalCodeList = data;
            if (data.length === 1) {
                this.Form.Driver1_PostalCode = data[0];
            }
        });
    }

  }

  Form_Driver2_Province_Change() {

    this.Form.Driver2_District = '';
    this.Driver2DistrictList = [];
    this.Form.Driver2_SubDistrict = '';
    this.Driver2SubDistrictList = [];
    this.Form.Driver2_PostalCode = '';
    this.Driver2PostalCodeList = [];
    if (this.Form.Driver2_Province !== '') {
        this.$http.call({
            method: "post",
            url: "../Data/GetDistrict",
            data: { province: this.Form.Driver2_Province }
        }).success((data, status) => {
            this.Driver2DistrictList = data;
        });
    }

  }

  Form_Driver2_District_Change() {

    this.Form.Driver2_SubDistrict = '';
    this.Driver2SubDistrictList = [];
    this.Form.Driver2_PostalCode = '';
    this.Driver2PostalCodeList = [];
    if (this.Form.Driver2_District !== '') {
        this.$http.call({
            method: "post",
            url: "../Data/GetSubDistrict",
            data: { province: this.Form.Driver2_Province, district: this.Form.Driver2_District }
        }).success((data, status) => {
            this.Driver2SubDistrictList = data;
        });
    }

  }

  Form_Driver2_SubDistrict_Change() {

    this.Form.Driver2_PostalCode = '';
    this.Driver2PostalCodeList = [];
    if (this.Form.Driver2_SubDistrict !== '') {
        this.$http.call({
            method: "post",
            url: "../Data/GetZipcode",
            data: { province: this.Form.Driver2_Province, district: this.Form.Driver2_District, subdist: this.Form.Driver2_SubDistrict }
        }).success((data, status) => {
            this.Driver2PostalCodeList = data;
            if (data.length === 1) {
                this.Form.Driver2_PostalCode = data[0];
            }
        });
    }

  }

  Form_BuyCompulsoryClick() {

    this.Form.BuyCompulsory = this.Form.BuyCompulsory ? false : true;

  }

  getFileAttach() {

    this.$http.get("../CheckCar/BuyInsure_GetAttach")
        .success((res) => {
            this.pageService.checkInSession(res);
            this.FileAttach = res.Data;
        });

  }

  fileAttachDelClick(fname) {

    this.$http.post("Data/FileUpload", { method: 'Delete', fileName: fname, key: this.UploadKey })
        .success((res) => {
            this.getFileAttach();
        });

  }

  btnBackClick() {

    if (this.routeParams.quotationNo !== undefined) { }
    else {
        let polType = '';
        for (let i = 0; i < this.Filter.PolTypeList.length; i++) {
            if (this.Filter.PolTypeList[i]['ItemChecked'])
                polType += (polType !== '' ? ',' : '|cp=') + this.Filter.PolTypeList[i]['ItemID'];
        }
        let renovType = '';
        for (let i = 0; i < this.Filter.RenovTypeList.length; i++) {
            if (this.Filter.RenovTypeList[i]['ItemChecked'])
                renovType += (renovType !== '' ? ',' : '|rt=') + this.Filter.RenovTypeList[i]['ItemID'];
        }
        let param = 'jt=' + this.Filter.JobType + '|cb=' + this.Filter.CarBrand + '|cbn=' + this.Filter.CarBrandName + '|cm=' + this.Filter.CarModel + '|cmn=' + this.Filter.CarModelName + '|cbd=' + this.Filter.CarBody + '|cus=' + this.Filter.CarUse + '|cpv=' + this.Filter.CarProv + '|cy=' + this.Filter.CarYear + '|es=' + this.Filter.EngineSize +
            '|ds=' + this.Filter.DoorSize + '|ts=' + this.Filter.Transmission + '|ft=' + this.Filter.FuelType + '|si=' + this.Filter.SumInsure + polType + renovType + (this.Filter.SaleType ? '|st=' + this.Filter.SaleType : '');
        $window.location.href = '#/search/' + param;
    }

  }

  refreshSendImageDatePicker() {

    if (typeof window.initSendImageDatePicker === 'function') {
        setTimeout(window.initSendImageDatePicker, 0);
    }

  }

  checkInsuredType() {

    let insuredTitleType = this.pageService.titlePersonData.filter((el) => { return el === this.Form.InsuredTitle; }).length.toString();
    if ((this.InsuredTitleType === '0' && this.Form.InsuredType === '2') || (this.InsuredTitleType === '1' && this.Form.InsuredType !== '2')) {
        return true;
    }
    else {
        return false;
    }

  }

  prepareSubmitModel() {

    let model = this.copy(this.Form);
    if (!model.BuyCompulsory) {
        model.CPEffectiveDt = '';
        model.CPExpirationDt = '';
    }
    return model;

  }

  captureCpConfirmSnapshot() {

    return {
        volEff: this.Form.EffectiveDt || '',
        volExp: this.Form.ExpirationDt || '',
        cpEff: this.Form.CPEffectiveDt || '',
        cpExp: this.Form.CPExpirationDt || '',
        cpPrem: String(this.Form.CPNetPrem || ''),
        total: String(this.Form.NetPremTotal || '')
    };

  }

  isCpConfirmSnapshotCurrent() {

    let snap = this.CPConfirmSnapshot;
    if (!snap || !this.Form) { return false; }
    let current = this.captureCpConfirmSnapshot();
    return snap.volEff === current.volEff &&
        snap.volExp === current.volExp &&
        snap.cpEff === current.cpEff &&
        snap.cpExp === current.cpExp &&
        snap.cpPrem === current.cpPrem &&
        snap.total === current.total;

  }

  openCpConfirmModal() {

    this.refreshCpCoverageState();
    this.VoluntaryCoverageDays = this.pageService.getCoverageDays(this.Form.EffectiveDt, this.Form.ExpirationDt);
    this.VoluntaryCoverageLabel = this.formatCoverageDaysLabel(this.VoluntaryCoverageDays);
    this.CPConfirmSnapshot = this.captureCpConfirmSnapshot();
    this.$j('#modalCPConfirm').modal('show');

  }

  submitBuyInsure() {

    if (this.TextBuyAction !== this.TextBuy) { return; }
    this.TextBuyAction = this.routeParams.jobType === '2' ? 'กำลังสร้างใบเสนอเบี้ย' : 'กำลังสร้างใบคำขอ';
    this.$http.call({
        method: "post",
        url: "../CheckCar/BuyInsure_Submit",
        data: {
            model: this.prepareSubmitModel(),
            uploadKey: this.UploadKey,
            carBrand: this.CarBrandName,
            carModel: this.CarModelName,
            carYear: this.CarYear,
            engineSize: this.routeParams.engineSize,
            id: this.routeParams.key
        }
    }).success((data, status) => {
        if (this.pageService.checkInSession(data)) {
            if (data.Action) {
                this.BtnSaveHide = true;
                let html = '<div class="row">' +
                    '<div onclick="this.goToListPage()" class="col-sm-6"><p><button class="btn btn-primary btn-lg btn-block"><i class="fa fa-reply"></i> ' + (this.routeParams.jobType === '2' ? 'ไปหน้ารายงานการขาย' : 'ไปหน้ารายการใบคำขอ') + '</button></p></div>' +
                    '<div onclick="this.goToPrint(\'' + data.PolOrderKey + '\')" class="col-sm-6"><p><button class="btn btn-success btn-lg btn-block"><i class="fa fa-print"></i> ' + (this.routeParams.jobType === '2' ? 'พิมพ์ใบเสนอเบี้ย' : 'พิมพ์ใบคำขอ') + '</button></p></div>' +
                    '</div>';
                this.pageService.alertHtmlSuccess(this.routeParams.jobType === '2' ? 'สร้างใบเสนอเบี้ยเรียบร้อยแล้ว' : 'สร้างใบคำขอเรียบร้อยแล้ว', html, false);
            }
            else {
                this.TextBuyAction = this.TextBuy;
                if (data.Message === 'err1') {
                    this.pageService.alertError('โปรดติดต่อผู้ดูแลระบบหรือเจ้าหน้าที่');
                }
                else {
                    this.pageService.alertError(data.Message);
                }
            }
        }
    }).error(() => {
        this.TextBuyAction = this.TextBuy;
    });

  }

  btnConfirmCPSubmit() {

    if (this.IsCPPremiumLoading || this.IsCPPremiumPending || this.CPDateError || !this.IsCPPremiumReady || this.CPPremiumError) {
        this.pageService.alertWarning(this.CPPremiumError || this.CPDateError || "ยังไม่สามารถยืนยันเบี้ย พ.ร.บ. ได้");
        return;
    }
    if (!this.isCpConfirmSnapshotCurrent()) {
        this.pageService.alertWarning("ข้อมูลวันที่หรือเบี้ยมีการเปลี่ยนแปลง กรุณายืนยันสรุปอีกครั้ง");
        this.openCpConfirmModal();
        return;
    }
    this.$j('#modalCPConfirm').modal('hide');
    this.submitBuyInsure();

  }

  btnSubmitClick() {

    if (this.Form.PolicyStatus === 'R' && this.Form.Renewyr === '') {
        this.pageService.alertWarning("โปรดระบุต่ออายุปีที่");
    }
    else if (this.Form.PolicyStatus === 'R' && this.Form.PreviousPolicyNumber === '') {
        this.pageService.alertWarning("โปรดระบุเลข กธ. ปีที่แล้ว");
    }
    else if (this.Form.JobType !== '2' && this.Form.EffectiveDt === '') {
        this.pageService.alertWarning("โปรดระบุวันเริ่มคุ้มครอง");
    }
    else if (this.Form.InsuredTitle === '') {
        this.pageService.alertWarning("โปรดระบุคำนำหน้า");
    }
    else if (this.Form.InsuredName === '') {
        this.pageService.alertWarning("โปรดระบุชื่อผู้ประกัน");
    }
    else if ((this.Form.InsuredType === '1' || this.Form.InsuredType === '3') && (this.Form.InsuredSurname === null || this.Form.InsuredSurname === '')) {
        this.pageService.alertWarning("โปรดระบุนามสกุลผู้ประกัน");
    }
    else if (this.Form.InsuredUniqueID === '') {
        switch (this.Form.InsuredType) {
            case '1':
                this.pageService.alertWarning("โปรดระบุเลขบัตรประชาชน");
                break;
            case '2':
                this.pageService.alertWarning("โปรดระบุเลขที่นิติบุคคล");
                break;
            case '3':
                this.pageService.alertWarning("โปรดระบุ Passport No");
                break;
        }
    }
    else if (this.Form.InsuredType === '') {
        this.pageService.alertWarning("โปรดระบุประเภทผู้ประกัน");
    }
    else if (!this.checkInsuredType()) {
        this.pageService.alertWarning("โปรดระบุคำนำหน้าให้สอดคล้องกับประเภทผู้ประกัน");
    }
    else if ((this.Form.BirthDt === '' || this.Form.BirthDt === null) && (this.Form.InsuredType === '1' || this.Form.InsuredType === '3')) {
        this.pageService.alertWarning("โปรดระบุวันเกิด");
    }
    else if ((this.Form.OccupationID === '' || this.Form.OccupationID === null) && (this.Form.InsuredType === '1' || this.Form.InsuredType === '3')) {
        this.pageService.alertWarning("โปรดระบุอาชีพ");
    }
    else if (this.Form.EmailAddr !== '' && this.Form.EmailAddr !== null && !this.pageService.isEmail(this.Form.EmailAddr)) {
        this.pageService.alertWarning("โปรดระบุอีเมล์ในที่อยู่ตามทะเบียนบ้านให้ถูกต้อง");
    }
    else if (!this.pageService.isPhoneNumber(this.Form.MobilePhoneNumber, 10, false) ||
        !this.pageService.isPhoneNumber(this.Form.PhoneNumber, 9, false)) {
        this.pageService.alertWarning("โปรดระบุเบอร์มือถือ/เบอร์บ้าน ในที่อยู่ตามทะเบียนบ้านให้ถูกต้อง");
    }
    else if (this.Form.Cont_HouseNo === '' || this.Form.Cont_HouseNo === null) {
        this.pageService.alertWarning("โปรดระบุเลขที่ในที่อยู่ปัจจุบัน");
    }
    else if (this.Form.Cont_Province === '' || this.Form.Cont_Province === null) {
        this.pageService.alertWarning("โปรดระบุจังหวัดในที่อยู่ปัจจุบัน");
    }
    else if (this.Form.Cont_District === '' || this.Form.Cont_District === null) {
        this.pageService.alertWarning("โปรดระบุเขต/อำเภอในที่อยู่ปัจจุบัน");
    }
    else if (this.Form.Cont_SubDistrict === '' || this.Form.Cont_SubDistrict === null) {
        this.pageService.alertWarning("โปรดระบุแขวง/ตำบลในที่อยู่ปัจจุบัน");
    }
    else if (this.Form.Cont_PostalCode === '' || this.Form.Cont_PostalCode === null) {
        this.pageService.alertWarning("โปรดระบุรหัสไปรษณีย์ในที่อยู่ปัจจุบัน");
    }
    else if (!this.pageService.isPhoneNumber(this.Form.Cont_MobilePhone, 10, true) ||
        !this.pageService.isPhoneNumber(this.Form.Cont_PhoneNumber, 9, false)) {
        this.pageService.alertWarning("โปรดระบุเบอร์มือถือ/เบอร์บ้าน ในที่อยู่ปัจจุบันให้ถูกต้อง");
    }
    else if (this.Form.Cont_EmailAddr !== '' && this.Form.Cont_EmailAddr !== null && !this.pageService.isEmail(this.Form.Cont_EmailAddr)) {
        this.pageService.alertWarning("โปรดระบุอีเมล์ในที่อยู่ปัจจุบันให้ถูกต้อง");
    }
    else if (this.CarBrandName === '') {
        this.pageService.alertWarning("โปรดระบุยี่ห้อรถ");
    }
    else if (this.CarModelName === '') {
        this.pageService.alertWarning("โปรดระบุรุ่นรถ");
    }
    else if (this.Form.SeatingCapacity === '') {
        this.pageService.alertWarning("โปรดระบุจำนวนที่นั่ง");
    }
    else if (this.Form.ChassisSerialNumber === '') {
        this.pageService.alertWarning("โปรดระบุเลขตัวถัง");
    }
    else if (this.Form.Registration === '') {
        this.pageService.alertWarning("โปรดระบุเลขทะเบียน");
    }
    else if (this.Form.RegisteredProvCd === '') {
        this.pageService.alertWarning("โปรดระบุทะเบียนจังหวัด");
    }
    else if (this.Form.LicensePlateType === '') {
        this.pageService.alertWarning("โปรดระบุประเภททะเบียน");
    }
    else if (this.Form.Driver1_Email !== '' && this.Form.Driver1_Email !== null && !this.pageService.isEmail(this.Form.Driver1_Email)) {
        this.pageService.alertWarning("โปรดระบุอีเมล์ในข้อมูลผู้ขับขี่ที่ 1 ให้ถูกต้อง");
    }
    else if (!this.pageService.isPhoneNumber(this.Form.Driver1_MobilePhoneNumber, 10, false) ||
        !this.pageService.isPhoneNumber(this.Form.Driver1_PhoneNumber, 9, false)) {
        this.pageService.alertWarning("โปรดระบุเบอร์มือถือ/เบอร์บ้าน ในข้อมูลผู้ขับขี่ที่ 1 ให้ถูกต้อง");
    }
    else if (this.Form.Driver2_Email !== '' && this.Form.Driver2_Email !== null && !this.pageService.isEmail(this.Form.Driver2_Email)) {
        this.pageService.alertWarning("โปรดระบุอีเมล์ในข้อมูลผู้ขับขี่ที่ 2 ให้ถูกต้อง");
    }
    else if (!this.pageService.isPhoneNumber(this.Form.Driver2_MobilePhoneNumber, 10, false) ||
        !this.pageService.isPhoneNumber(this.Form.Driver2_PhoneNumber, 9, false)) {
        this.pageService.alertWarning("โปรดระบุเบอร์มือถือ/เบอร์บ้าน ในข้อมูลผู้ขับขี่ที่ 2 ให้ถูกต้อง");
    }
    else if (!this.pageService.isPhoneNumber(this.Form.CarInspectionContract, 10, false)) {
        this.pageService.alertWarning("โปรดระบุเบอร์โทรผู้ติดต่อให้ถูกต้อง");
    }
    else if (this.Package.CampaignCode == 'KB2PG' && this.FileAttach.length == 0) {
        this.pageService.alertWarning("โปรดแนบเอกสารสำเนาสมุดบัญชีเงินฝากธนาคาร");
    }
    else if (this.Package.ClassNo === 1 && this.JobType !== '2' && (this.Form.TypeSendImage === '' || this.Form.TypeSendImage === null)) {
        this.pageService.alertWarning("โปรดระบุวิธีการส่งรูปรถยนต์");
    }
    else if (this.Package.ClassNo === 1 && this.JobType !== '2' && this.Form.TypeSendImage === '1' && this.Form.SendImageDate === '') {
        this.pageService.alertWarning("โปรดระบุวันที่เพื่อให้เจ้าหน้าที่ติดต่อกลับ");
    }
    else if (this.Package.ClassNo === 1 && this.JobType !== '2' && this.Form.TypeSendImage === '1' && this.Form.ContactTime === '') {
        this.pageService.alertWarning("โปรดระบุช่วงเวลาเพื่อให้เจ้าหน้าที่ติดต่อกลับ");
    }
    else if (this.Form.IsAccept !== 'Y') {
        this.pageService.alertWarning("กรุณาคลิกยืนยันการพิสูจน์ทราบตัวตนลูกค้า");
    }
    else if (this.Form.BuyCompulsory && this.getCpCoverageDateError()) {
        this.pageService.alertWarning(this.getCpCoverageDateError());
    }
    else if (this.Form.BuyCompulsory && this.IsCPPremiumLoading) {
        this.pageService.alertWarning("ระบบกำลังคำนวณเบี้ย พ.ร.บ. กรุณารอสักครู่");
    }
    else if (this.Form.BuyCompulsory && (!this.IsCPPremiumReady || this.CPPremiumError)) {
        this.pageService.alertWarning(this.CPPremiumError || "ยังไม่สามารถยืนยันเบี้ย พ.ร.บ. ได้ กรุณาคำนวณเบี้ยใหม่");
    }
    else if (this.Form.BuyCompulsory) {
        this.openCpConfirmModal();
    }
    else {
        this.clearCpCoverageDates();
        this.submitBuyInsure();
    }

  }

  goToListPage() {

    swal.closeModal();
    $window.location.href = this.routeParams.jobType == "2" ? '../Member/#/report-order/k-car' : '../Member/#/order';

  }

  goToPrint(id) {

    $window.open('../Reports/Preview.aspx?report=application&jobtype=' + this.routeParams.jobType + '&id=' + id);

  }

  btnGotoRegister() {

    this.setRegisForm();
    this.$j('#modalLogin').modal('hide');
    this.$j('#modalRegis').modal('show');

  }

  btnBackToLogin() {

    this.setLoginForm();
    this.$j('#modalRegis').modal('hide');
    this.$j('#modalLogin').modal('show');

  }

  btnLoginSubmit() {

    if (this.Login.Email === '') {
        this.pageService.alertWarning("โปรดระบุอีเมล์หรือรหัสผู้ใช้");
    }
    else if (this.Form.Password === '') {
        this.pageService.alertWarning("โปรดระบุรหัสผ่าน");
    }
    else {
        this.BtnLoginText = 'กำลังตรวจสอบ';
        this.$http.call({
            method: "post",
            url: "BuyInsure_Login",
            data: { username: this.Login.Email, password: this.Login.Password }
        }).success((data, status) => {
            this.BtnLoginText = 'เข้าสู่ระบบ';
            if (data.Action) {
                this.Form.IsMember = data.Action;
                this.Form.Agent = data.Agent.toString();
                this.Form.Email = data.Email;
                this.Form.Name = data.Name;
                this.$j('#modalLogin').modal('hide');
            }
            else {
                if (data.Message === 'err1') {
                    this.pageService.alertError('รหัสผู้ใช้หรือรหัสผ่านไม่ถูกต้อง');
                }
                else {
                    this.pageService.alertError(data.Message);
                }
            }
        });
    }

  }

  btnRegisSubmit() {

    if (this.Regis.FullName === '') {
        this.pageService.alertWarning("โปรดระบุชื่อ-นามสกุล");
    }
    else if (this.Regis.Email === '') {
        this.pageService.alertWarning("โปรดระบุอีเมล์");
    }
    else if (!this.pageService.isEmail(this.Regis.Email)) {
        this.pageService.alertWarning("โปรดระบุอีเมล์ให้ถูกต้อง");
    }
    else if (this.Regis.Password === '') {
        this.pageService.alertWarning("โปรดระบุรหัสผ่าน");
    }
    else if (this.Regis.Password !== this.Regis.ConfPassword) {
        this.pageService.alertWarning("โปรดระบุยืนยันรหัสผ่านให้ถูกต้อง");
    }
    else {
        this.BtnRegisText = 'กำลังสมัครสมาชิก';
        this.$http.call({
            method: "post",
            url: "BuyInsure_Register",
            data: { fullname: this.Regis.FullName, email: this.Regis.Email, password: this.Regis.Password }
        }).success((data, status) => {
            this.BtnRegisText = 'สมัครสมาชิก';
            if (data.Action) {
                this.Form.IsMember = data.Action;
                this.Form.Agent = data.Agent.toString();
                this.Form.Name = this.Regis.FullName;
                this.Form.Email = this.Regis.Email;
                this.Login.Email = this.Regis.Email;
                this.Login.Password = this.Regis.Password;
                this.$j('#modalRegis').modal('hide');
                this.$j('#modalLogin').modal('show');
            }
            else {
                if (data.Message === 'err1') {
                    this.pageService.alertError('มีอีเมล์นี้เป็นสมาชิกอยู่ในระบบแล้ว กรุณาตรวจสอบใหม่อีกครั้ง');
                }
                else {
                    this.pageService.alertError(data.Message);
                }
            }
        });
    }

  }

}
