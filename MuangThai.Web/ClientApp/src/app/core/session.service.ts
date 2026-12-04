import { Injectable, inject } from '@angular/core';
import { Router } from '@angular/router';
import { NoticeService } from './notice.service';

/** แทน pageService.checkInSession: ถ้าเซสชันหมดอายุให้กลับไปหน้าเข้าสู่ระบบ */
@Injectable({ providedIn: 'root' })
export class SessionService {
  private readonly router = inject(Router);
  private readonly notice = inject(NoticeService);

  check(res: { InSession?: boolean } | null | undefined): boolean {
    if (res && res.InSession === false) {
      this.notice.warning('กรุณาเข้าสู่ระบบก่อนใช้งาน (หรือเซสชันหมดอายุ)');
      void this.router.navigateByUrl('/login');
      return false;
    }
    return true;
  }
}
