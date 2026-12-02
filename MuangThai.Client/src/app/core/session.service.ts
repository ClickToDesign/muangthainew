import { Injectable, inject } from '@angular/core';
import { Router } from '@angular/router';

/** แทน pageService.checkInSession: ถ้าเซสชันหมดอายุให้กลับไปหน้าเข้าสู่ระบบ */
@Injectable({ providedIn: 'root' })
export class SessionService {
  private readonly router = inject(Router);

  check(res: { InSession?: boolean } | null | undefined): boolean {
    if (res && res.InSession === false) {
      void this.router.navigateByUrl('/login');
      return false;
    }
    return true;
  }
}
