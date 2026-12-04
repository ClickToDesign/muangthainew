import { ChangeDetectionStrategy, Component, input, output } from '@angular/core';

/** ช่องกรอกข้อมูลแบบผูกกับ property ของ object ด้วยชื่อคีย์ (ลดโค้ดซ้ำของฟอร์มใหญ่) */
@Component({
  selector: 'app-field',
  changeDetection: ChangeDetectionStrategy.Default,
  template: `
    <label>{{ label() }}
      @if (options(); as opts) {
        <select [name]="key()" (change)="set($any($event.target).value)">
          <option value="">-- เลือก --</option>
          @for (o of opts; track o.value) { <option [value]="o.value" [selected]="'' + (model()[key()] ?? '') === '' + o.value">{{ o.text }}</option> }
        </select>
      } @else if (type() === 'textarea') {
        <textarea [name]="key()" rows="3" [value]="model()[key()] ?? ''" (input)="set($any($event.target).value)"></textarea>
      } @else {
        <input [name]="key()" [type]="type()" [value]="model()[key()] ?? ''" [disabled]="disabled()" [placeholder]="placeholder()"
               (input)="set($any($event.target).value)" (change)="changed.emit(model()[key()])" />
      }
    </label>
  `,
})
export class Field {
  readonly label = input.required<string>();
  readonly model = input.required<Record<string, any>>();
  readonly key = input.required<string>();
  readonly type = input<'text' | 'email' | 'tel' | 'number' | 'textarea'>('text');
  readonly options = input<{ value: string | number; text: string }[] | null>(null);
  readonly disabled = input(false);
  readonly placeholder = input('');
  readonly changed = output<unknown>();
  set(v: string) { this.model()[this.key()] = v; this.changed.emit(v); }
}

