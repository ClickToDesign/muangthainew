import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { environment } from '../../environments/environment';

/** รูปแบบผลลัพธ์มาตรฐานที่ฝั่ง MVC ส่งกลับ (Json(new { Action, Message, Data, InSession })) */
export interface ApiResult<T = unknown> {
  Action?: boolean;
  Message?: string;
  InSession?: boolean;
  Data?: T;
  TotalCount?: number;
}

/** ทุกคำขอไป /api/* (same origin) — path เดิมแบบ /{Controller}/{Action} จะถูกเติม /api ให้ */
export const url = (p: string) => (p.startsWith(environment.apiBase + '/') ? p : environment.apiBase + p);

/**
 * ตัวเรียก API ของ MuangThai.Web (ASP.NET Core MVC)
 * ใช้ path เดิมแบบ /{Controller}/{Action} จึงเรียก action เดิมได้โดยไม่ต้องแก้ฝั่งเซิร์ฟเวอร์
 */
@Injectable({ providedIn: 'root' })
export class ApiService {
  private readonly http = inject(HttpClient);

  get<T>(path: string, params?: Record<string, string | number | boolean>): Promise<T> {
    return firstValueFrom(this.http.get<T>(url(path), { params }));
  }

  post<T>(path: string, body: unknown = {}): Promise<T> {
    return firstValueFrom(this.http.post<T>(url(path), body));
  }
}
