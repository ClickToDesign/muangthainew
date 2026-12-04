import { ChangeDetectionStrategy, Component, signal } from '@angular/core';

const KEY = 'mti-cookie-consent';

/** แถบแจ้งการใช้คุกกี้ (PDPA) เหมือนเว็บลูกค้า — ระบบนี้ใช้เฉพาะคุกกี้ที่จำเป็น (เข้าสู่ระบบ/ความปลอดภัย) */
@Component({
  selector: 'app-cookie-banner',
  changeDetection: ChangeDetectionStrategy.Default,
  template: `
    @if (visible()) {
      <div class="cookie-banner" role="dialog" aria-label="การใช้คุกกี้">
        <div class="cookie-text">
          <strong>เว็บไซต์นี้ใช้คุกกี้</strong>
          <p>เราขออนุญาตใช้คุกกี้ (cookie) เพื่อเพิ่มประสิทธิภาพและความพึงพอใจของท่านในการได้รับการเสนอข้อมูลและเนื้อหาต่างๆ ทั้งนี้ ท่านมั่นใจได้ว่าเราจะดูแลและรักษาความปลอดภัยข้อมูลของท่านเป็นอย่างดี
            ท่านสามารถศึกษารายละเอียดการใช้คุกกี้ได้ที่ โดยคลิก "การตั้งค่าคุกกี้"</p>
          @if (settings()) {
            <p class="cookie-detail">ระบบนี้ใช้เฉพาะคุกกี้ที่จำเป็นต่อการทำงาน ได้แก่ การเข้าสู่ระบบ ความปลอดภัย (CSRF) และการจดจำเซสชัน ไม่ใช้คุกกี้เพื่อการโฆษณาหรือติดตามพฤติกรรม</p>
          }
        </div>
        <div class="cookie-actions">
          <a href="#" (click)="$event.preventDefault(); settings.set(!settings())">การตั้งค่าคุกกี้</a>
          <button type="button" (click)="accept()">ยอมรับทั้งหมด</button>
        </div>
      </div>
    }`,
  styles: [`
    .cookie-banner { position: fixed; left: 16px; right: 16px; bottom: 16px; z-index: 2000; background: #fff; border-radius: 10px;
      box-shadow: 0 4px 24px rgba(0,0,0,.25); padding: 14px 20px; display: flex; gap: 20px; align-items: center; flex-wrap: wrap; }
    .cookie-text { flex: 1 1 420px; font-size: 13px; color: #333; }
    .cookie-text strong { display: block; margin-bottom: 4px; }
    .cookie-text p { margin: 0 0 4px; line-height: 1.5; }
    .cookie-detail { color: #555; }
    .cookie-actions { display: flex; gap: 18px; align-items: center; }
    .cookie-actions a { color: #1a73e8; text-decoration: underline; font-size: 14px; }
    .cookie-actions button { background: #3b95f1; color: #fff; border: 0; border-radius: 6px; padding: 10px 22px; font-weight: 600; cursor: pointer; }
  `],
})
export class CookieBanner {
  protected readonly visible = signal(!CookieBanner.read());
  protected readonly settings = signal(false);

  private static read(): boolean { try { return localStorage.getItem(KEY) === '1'; } catch { return false; } }
  protected accept() { try { localStorage.setItem(KEY, '1'); } catch { /* บล็อกอยู่ก็ปิดแถบเฉพาะรอบนี้ */ } this.visible.set(false); }
}
