import { ChangeDetectionStrategy, Component } from '@angular/core';
import { RouterOutlet } from '@angular/router';

/** ขอบเขตหน้าสำหรับสมาชิก (ครอบด้วย memberGuard ใน app.routes.ts) — ใช้เปลือกของ PublicLayout ที่อยู่ด้านนอก */
@Component({ selector: 'app-member-layout', changeDetection: ChangeDetectionStrategy.Default, imports: [RouterOutlet], template: '<router-outlet />' })
export class MemberLayout {}
