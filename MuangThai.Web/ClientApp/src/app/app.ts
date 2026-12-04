import { ChangeDetectionStrategy, Component, inject, OnInit } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { AuthService } from './core/auth.service';

/** Root: เริ่มต้น CSRF token แล้วให้ Layout (public/member/admin) ตาม route เป็นผู้แสดงผล */
// ChangeDetection = Default: หน้าที่พอร์ตจาก AngularJS ใช้ฟิลด์ธรรมดา ต้องให้ทั้งต้นไม้ถูกตรวจทุกครั้ง (Angular 22 ตั้งค่าเริ่มต้นเป็น OnPush)
@Component({ selector: 'app-root', changeDetection: ChangeDetectionStrategy.Default, imports: [RouterOutlet], template: '<router-outlet />' })
export class App implements OnInit {
  private readonly auth = inject(AuthService);
  async ngOnInit() { await this.auth.csrf(); }
}
