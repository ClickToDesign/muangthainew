import { Injectable, signal } from '@angular/core';

export interface Notice {
  kind: 'success' | 'warning' | 'error';
  text: string;
}

/** ข้อความแจ้งเตือนกลาง (แทน SweetAlert ใน AngularJS เดิม) */
@Injectable({ providedIn: 'root' })
export class NoticeService {
  readonly current = signal<Notice | null>(null);

  success(text: string) { this.current.set({ kind: 'success', text }); }
  warning(text: string) { this.current.set({ kind: 'warning', text }); }
  error(text: string) { this.current.set({ kind: 'error', text }); }
  clear() { this.current.set(null); }
}
