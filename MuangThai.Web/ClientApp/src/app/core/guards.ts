import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { AuthService } from './auth.service';

/** ต้องเป็นสมาชิกที่ล็อกอินแล้ว (ฝั่ง server ตรวจซ้ำทุก API — guard นี้เพื่อประสบการณ์ใช้งานเท่านั้น) */
export const memberGuard: CanActivateFn = async () => {
  const auth = inject(AuthService); const router = inject(Router);   // inject() ต้องเรียกก่อน await
  const me = await auth.refresh();
  return me.IsMember ? true : router.createUrlTree(['/login']);
};

export const adminGuard: CanActivateFn = async () => {
  const auth = inject(AuthService); const router = inject(Router);
  const me = await auth.refresh();
  return me.IsAdmin ? true : router.createUrlTree(['/webadmin/login']);
};
