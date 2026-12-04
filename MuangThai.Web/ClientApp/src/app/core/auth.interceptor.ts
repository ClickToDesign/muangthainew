import { HttpErrorResponse, HttpInterceptorFn, HttpResponse } from '@angular/common/http';
import { catchError, of, throwError } from 'rxjs';

/**
 * เซิร์ฟเวอร์ตอบ 401 เมื่อยังไม่ล็อกอิน/เซสชันหมดอายุ (idle 30 นาที) — แปลงเป็นรูปแบบ { InSession: false }
 * ที่หน้าเว็บทุกหน้าเข้าใจอยู่แล้ว (SessionService.check พากลับหน้าเข้าสู่ระบบ) จะได้ไม่ขึ้น "เกิดข้อผิดพลาด" ทั่วไป
 */
export const authInterceptor: HttpInterceptorFn = (req, next) =>
  next(req).pipe(
    catchError((e: unknown) => {
      if (e instanceof HttpErrorResponse && e.status === 401 && req.url.startsWith('/api/')) {
        return of(new HttpResponse({ status: 200, body: { InSession: false, Action: false } }));
      }
      return throwError(() => e);
    }),
  );
