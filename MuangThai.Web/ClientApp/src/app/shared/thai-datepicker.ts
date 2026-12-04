import { Directive, ElementRef, OnDestroy, OnInit, inject } from '@angular/core';

declare const jQuery: any;

const BASE = '/assets/mti/jqueryui/';
let loading: Promise<void> | null = null;

function loadScript(src: string) {
  return new Promise<void>((res, rej) => {
    const s = document.createElement('script'); s.src = src; s.onload = () => res(); s.onerror = () => rej(new Error(src)); document.head.appendChild(s);
  });
}
/** โหลด jQuery + jQuery UI datepicker + ส่วนเสริมปีพุทธศักราช (ไฟล์ชุดเดียวกับเว็บเดิม) ครั้งเดียวต่อหน้า */
function ensureLibs() {
  if (!loading) {
    const css = document.createElement('link'); css.rel = 'stylesheet'; css.href = BASE + 'jquery-ui.css'; document.head.appendChild(css);
    loading = (async () => {
      if (!(window as any).jQuery) await loadScript(BASE + 'jquery-2.1.4.js');
      await loadScript(BASE + 'jquery-ui.js');
      await loadScript(BASE + 'jquery-ui.offset.datepicker.min.js');
    })();
  }
  return loading;
}

const TH = {
  dateFormat: 'dd/mm/yy', isBuddhist: true, changeMonth: true, changeYear: true,
  dayNamesMin: ['อา.', 'จ.', 'อ.', 'พ.', 'พฤ.', 'ศ.', 'ส.'],
  monthNames: ['มกราคม', 'กุมภาพันธ์', 'มีนาคม', 'เมษายน', 'พฤษภาคม', 'มิถุนายน', 'กรกฎาคม', 'สิงหาคม', 'กันยายน', 'ตุลาคม', 'พฤศจิกายน', 'ธันวาคม'],
  monthNamesShort: ['ม.ค.', 'ก.พ.', 'มี.ค.', 'เม.ย.', 'พ.ค.', 'มิ.ย.', 'ก.ค.', 'ส.ค.', 'ก.ย.', 'ต.ค.', 'พ.ย.', 'ธ.ค.'],
  beforeShow: () => { setTimeout(() => jQuery('.ui-datepicker').css('z-index', 99990), 0); },
};

/**
 * ปฏิทินเลือกวันที่แบบเดียวกับ _DatePicker.cshtml เดิม (jQuery UI, พ.ศ., ภาษาไทย)
 * ใช้กับ input ที่มี class: datepicker | datepicker-birthday | datepicker-effdate | datepicker-cpeffdate | datepicker-cpexpdate
 * เมื่อเลือกวันที่จะยิงอีเวนต์ input/change เพื่อให้ ngModel อัปเดต
 */
@Directive({ selector: 'input.datepicker, input.datepicker-birthday, input.datepicker-effdate, input.datepicker-cpeffdate, input.datepicker-cpexpdate' })
export class ThaiDatepicker implements OnInit, OnDestroy {
  private readonly el = inject<ElementRef<HTMLInputElement>>(ElementRef).nativeElement;

  async ngOnInit() {
    await ensureLibs();
    const c = this.el.classList; const today = new Date();
    const opts: any = { ...TH };
    if (c.contains('datepicker-birthday')) {
      const min = new Date(), max = new Date(); min.setFullYear(today.getFullYear() - 100); max.setFullYear(today.getFullYear() - 18);
      Object.assign(opts, { minDate: min, maxDate: max, yearRange: 'c-100:+c+10' });
    } else if (c.contains('datepicker-effdate')) {
      Object.assign(opts, { changeYear: false, minDate: today, maxDate: '+6m', yearRange: 'c-100:+c+10' });
    } else if (c.contains('datepicker-cpeffdate')) {
      Object.assign(opts, { minDate: 0, maxDate: '+6m' });
    } else if (c.contains('datepicker-cpexpdate')) {
      Object.assign(opts, { minDate: 1, maxDate: '+2y' });
    }
    opts.onSelect = () => { this.el.dispatchEvent(new Event('input', { bubbles: true })); this.el.dispatchEvent(new Event('change', { bubbles: true })); };
    jQuery(this.el).datepicker(opts);
  }
  ngOnDestroy() { try { jQuery(this.el).datepicker('destroy'); } catch { /* ไลบรารียังไม่โหลด */ } }
}
