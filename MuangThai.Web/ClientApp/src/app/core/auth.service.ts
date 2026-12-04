import { Injectable, inject, signal } from '@angular/core';
import { Router } from '@angular/router';
import { ApiService } from './api.service';

export interface Me {
  IsMember: boolean; IsAdmin: boolean; FullName: string; Version: string; Permissions: string[];
}

/** สถานะผู้ใช้ปัจจุบันจาก /api/auth/me (ตัวตนอยู่ใน HttpOnly cookie — client ไม่เก็บ token) */
@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly api = inject(ApiService);
  private readonly router = inject(Router);
  readonly me = signal<Me>({ IsMember: false, IsAdmin: false, FullName: '', Version: '', Permissions: [] });

  /** ออก CSRF token (cookie XSRF-TOKEN) — เรียกตอนเริ่มแอป และหลังล็อกอิน/ล็อกเอาท์ */
  csrf() { return this.api.get('/api/auth/csrf'); }
  async refresh() { this.me.set(await this.api.get<Me>('/api/auth/me')); return this.me(); }

  async logoutMember() { await this.api.post('/api/auth/logout', { scope: 'member' }); await this.csrf(); await this.refresh(); await this.router.navigateByUrl('/login'); }
  async logoutAdmin() { await this.api.post('/api/auth/logout', { scope: 'admin' }); await this.csrf(); await this.refresh(); await this.router.navigateByUrl('/webadmin/login'); }
}
