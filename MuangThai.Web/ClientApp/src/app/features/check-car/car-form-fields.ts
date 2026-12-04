import { DecimalPipe } from '@angular/common';
import { ChangeDetectionStrategy, Component, inject, input } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { CarFormService } from './car-form';

/** กฎการแสดงประเภทกรมธรรม์ตามประเภทงาน (ตรงกับ ng-if ใน Views/Home/Index.cshtml เดิม) */
export function policyVisible(itemId: string, jobType: string): boolean {
  if (itemId === '2_2PBAO') return false;
  if (jobType === '1') return !['2_KB2PG', '3_3PBAO'].includes(itemId);
  if (jobType === '2') return !['2_KB2PG', '3_KMTP5', '3_TPSAVE', '3_3PBAO'].includes(itemId);
  return false;
}

/** ช่องกรอกข้อมูลรถ/กรมธรรม์ที่ใช้ร่วมกันระหว่างหน้าเช็คเบี้ยและหน้าผลค้นหา (ต้องมี CarFormService จากหน้าแม่) */
@Component({
  selector: 'app-car-form-fields',
  imports: [FormsModule, DecimalPipe],
  templateUrl: './car-form.html',
  changeDetection: ChangeDetectionStrategy.Default,
})
export class CarFormFields {
  protected readonly cf = inject(CarFormService);
  protected readonly policyVisible = policyVisible;
}
