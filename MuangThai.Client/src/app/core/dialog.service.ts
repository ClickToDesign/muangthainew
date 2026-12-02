import { Injectable } from '@angular/core';
import Swal from 'sweetalert2';

/** กล่องข้อความ/ยืนยัน (แทน pageService.alert* / confirm* ที่ใช้ SweetAlert 1 ใน AngularJS เดิม) */
@Injectable({ providedIn: 'root' })
export class DialogService {
  success(text: string, title = 'สำเร็จ!') {
    return Swal.fire({ title, text, icon: 'success', confirmButtonText: 'ตกลง' });
  }
  warning(text: string) {
    return Swal.fire({ title: 'แจ้งเตือน!', text, icon: 'warning', confirmButtonText: 'ตกลง' });
  }
  error(text: string) {
    return Swal.fire({ title: 'เกิดข้อผิดพลาด!', text, icon: 'error', confirmButtonText: 'ตกลง' });
  }
  async confirm(title: string, text: string): Promise<boolean> {
    const r = await Swal.fire({
      title, text, icon: 'info', showCancelButton: true, cancelButtonText: 'ยกเลิก', confirmButtonText: 'ยืนยัน',
    });
    return r.isConfirmed;
  }
  /** ขอข้อความ (เช่น เหตุผลการยกเลิก) คืน null ถ้ายกเลิก */
  async prompt(title: string, label: string): Promise<string | null> {
    const r = await Swal.fire({
      title, input: 'textarea', inputLabel: label, showCancelButton: true,
      cancelButtonText: 'ยกเลิก', confirmButtonText: 'ยืนยัน',
      inputValidator: v => (v && v.trim() ? null : 'โปรดระบุข้อมูล'),
    });
    return r.isConfirmed ? String(r.value) : null;
  }
}
