// ตัวแทน (shim) ของบริการเดิมใน AngularJS ($http, pageService, filterService) ให้โค้ดที่พอร์ตมาจาก Content/js/app.js
// ทำงานเหมือนเดิมแทบทุกบรรทัด โดยไม่ต้องเขียน logic ใหม่ (ลดความเสี่ยงที่พฤติกรรมจะต่างจากต้นฉบับ)
import { Injectable, inject } from '@angular/core';
import { Router } from '@angular/router';
import Swal from 'sweetalert2';
import { ApiService, url } from './api.service';

/** หน้าตา promise แบบ $http ของ AngularJS: .success(fn).error(fn) */
export class LegacyPromise {
  private okCb: ((data: any) => void) | null = null;
  private errCb: ((data: any, status: number) => void) | null = null;
  constructor(private readonly run: () => Promise<any>) {
    Promise.resolve().then(() => this.run()).then(d => this.okCb?.(d), (e: any) => this.errCb?.(e?.error ?? e, e?.status ?? 0));
  }
  success(fn: (data: any) => void) { this.okCb = fn; return this; }
  error(fn: (data: any, status: number) => void) { this.errCb = fn; return this; }
}

@Injectable({ providedIn: 'root' })
export class LegacyHttp {
  private readonly api = inject(ApiService);
  private norm(u: string) { return url('/' + u.replace(/^(\.\.\/|\.\/|\/)+/, '')); }
  get(u: string) { return new LegacyPromise(() => this.api.get(this.norm(u))); }
  post(u: string, data?: unknown) { return new LegacyPromise(() => this.api.post(this.norm(u), data ?? {})); }
  postForm(u: string, fd: FormData) { return new LegacyPromise(() => this.api.post(this.norm(u), fd)); }
  call(o: { method?: string; url: string; data?: unknown }) {
    return (o.method ?? 'get').toLowerCase() === 'post' ? this.post(o.url, o.data) : this.get(o.url);
  }
}

/** ข้อมูลการค้นหาล่าสุด (แทน filterService เดิม) */
@Injectable({ providedIn: 'root' })
export class FilterService {
  private model: any = {};
  setData(d: any) { this.model = d; }
  getData() { return this.model; }
}

@Injectable({ providedIn: 'root' })
export class LegacyPageService {
  private readonly router = inject(Router);
  titlePersonData: string[] = ["นาย", "นาง", "นางสาว", "คุณ", "เจ้า", "เจ้าอธิการ", "ดร.", "ดร.ม.ล.", "ทหารพราน", "น.อ.ดร.", "น.อ.รศ.", "นรต.", "ผศ.", "ผศ.ดร.", "พ.อ.ม.ร.ว.", "พล.ต.ม.ร.ว.", "ม.จ.", "ร.ต.ม.ล.", "ร.ต.อ.", "ร.ต.อ.ดร.", "ร.อ.ม.ร.ว.", "รศ.", "รศ.ดร.", "ศ.ดร.", "ศจ.", "ศจ.ดร.", "ส.อ.ม.ล.", "หม่อม", "อาจารย์"];

  checkInSession(res: any) {
    try { if (res && res.InSession === false) { void this.router.navigateByUrl('/login'); return false; } return true; } catch { return true; }
  }
  isEmail(email: string) { return /^([a-z\d!#$%&'*+\-\/=?^_`{|}~\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF]+(\.[a-z\d!#$%&'*+\-\/=?^_`{|}~\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF]+)*|"((([ \t]*\r\n)?[ \t]+)?([\x01-\x08\x0b\x0c\x0e-\x1f\x7f\x21\x23-\x5b\x5d-\x7e\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF]|\\[\x01-\x09\x0b\x0c\x0d-\x7f\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF]))*(([ \t]*\r\n)?[ \t]+)?")@(([a-z\d\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF]|[a-z\d\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF][a-z\d\-._~\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF]*[a-z\d\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])\.)+([a-z\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF]|[a-z\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF][a-z\d\-._~\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF]*[a-z\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])\.?$/i.test(email); }
  isPhoneNumber(phoneNumber: any, length: number, required: boolean) {
    if (phoneNumber === undefined || phoneNumber === null || phoneNumber === '') return !required;
    return new RegExp('^[0-9]{' + length + '}$').test(phoneNumber);
  }
  alertSuccess(text: string) { return Swal.fire({ title: 'บันทึกสำเร็จ!', text, icon: 'success', confirmButtonText: 'ตกลง' }); }
  alertSendSuccess(text: string) { return Swal.fire({ title: 'สำเร็จ!', text, icon: 'success', confirmButtonText: 'ตกลง' }); }
  alertWarning(text: string) { return Swal.fire({ title: 'แจ้งเตือน!', text, icon: 'warning', confirmButtonText: 'ตกลง' }); }
  alertError(text: string) { return Swal.fire({ title: 'เกิดข้อผิดพลาด!', text, icon: 'error', confirmButtonText: 'ตกลง' }); }
  alertHtml(title: string, text: string, html: string) { return Swal.fire({ title, text, icon: 'info', confirmButtonText: 'ตกลง', html }); }
  alertHtmlSuccess(title: string, html: string, showButton: boolean) {
    return Swal.fire({ title, icon: 'success', confirmButtonText: 'ตกลง', showCancelButton: false, allowOutsideClick: false, html, showConfirmButton: showButton });
  }
  confirm(title: string, text: string, cb: (ok: boolean) => void) {
    void Swal.fire({ title, text, icon: 'info', showCancelButton: true, cancelButtonText: 'ยกเลิก', confirmButtonText: 'ยืนยัน' }).then(r => cb(r.isConfirmed));
  }
  confirmHTML(title: string, html: string, cb: (ok: boolean) => void) {
    void Swal.fire({ title, icon: 'info', showCancelButton: true, cancelButtonText: 'ยกเลิก', confirmButtonText: 'ยืนยัน', html }).then(r => cb(r.isConfirmed));
  }
  confirmDelete(text: string, cb: (ok: boolean) => void) { this.confirm('ยืนยันการลบข้อมูล', text, cb); }

  isDateFormat(dateStr: string) {
    const m = (dateStr ?? '').match(/^(\d{2,2})(\/)(\d{2,2})\2(\d{4}|\d{4})$/);
    if (m == null) return false;
    const month = +m[3], day = +m[1], year = +m[4] - 543;
    if (month < 1 || month > 12 || day < 1 || day > 31) return false;
    if ((month == 4 || month == 6 || month == 9 || month == 11) && day == 31) return false;
    if (month == 2) { const leap = year % 4 == 0 && (year % 100 != 0 || year % 400 == 0); if (day > 29 || (day == 29 && !leap)) return false; }
    return true;
  }
  parseAppDate(dateStr: any): Date | null {
    if (!dateStr) return null;
    const parts = String(dateStr).split('/');
    if (parts.length !== 3) return null;
    const day = parseInt(parts[0], 10), month = parseInt(parts[1], 10) - 1; let year = parseInt(parts[2], 10);
    if (isNaN(day) || isNaN(month) || isNaN(year)) return null;
    if (year > 2400) year -= 543;
    const dt = new Date(year, month, day);
    if (isNaN(dt.getTime()) || dt.getFullYear() !== year || dt.getMonth() !== month || dt.getDate() !== day) return null;
    return dt;
  }
  formatAppDate(dt: Date | null) {
    if (!dt || isNaN(dt.getTime())) return '';
    return ('0' + dt.getDate()).slice(-2) + '/' + ('0' + (dt.getMonth() + 1)).slice(-2) + '/' + dt.getFullYear();
  }
  getCoverageDays(startStr: string, endStr: string) {
    const s = this.parseAppDate(startStr), e = this.parseAppDate(endStr);
    if (!s || !e || e < s) return 0;
    return Math.round((e.getTime() - s.getTime()) / 86400000);
  }
  getAge(birthday: Date, fromDate: Date) {
    const yearNow = fromDate.getFullYear(), monthNow = fromDate.getMonth(), dateNow = fromDate.getDate();
    const yearDob = birthday.getFullYear(), monthDob = birthday.getMonth(), dateDob = birthday.getDate();
    let yearAge = yearNow - yearDob, monthAge = 0, dateAge = 0;
    if (monthNow >= monthDob) monthAge = monthNow - monthDob; else { yearAge--; monthAge = 12 + monthNow - monthDob; }
    if (dateNow >= dateDob) dateAge = dateNow - dateDob; else { monthAge--; dateAge = 31 + dateNow - dateDob; if (monthAge < 0) { monthAge = 11; yearAge--; } }
    return { years: yearAge, months: monthAge, days: dateAge };
  }
}
