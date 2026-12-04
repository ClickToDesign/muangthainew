import { ChangeDetectionStrategy, Component, HostListener, inject, OnInit, signal } from '@angular/core';
import { NavigationEnd, Router, RouterLink, RouterOutlet } from '@angular/router';
import { filter } from 'rxjs';
import { ApiService } from '../../core/api.service';
import { AuthService } from '../../core/auth.service';
import { NoticeService } from '../../core/notice.service';
import { CookieBanner } from '../../shared/cookie-banner';

interface Company { CompName: string; Address_1: string; Address_2: string; Telephone: string; Email: string; OfficeTime_1: string; OfficeTime_2: string; }

/** โครงหน้าสาธารณะ/สมาชิก (ส่วนหัว/เมนู/ส่วนท้าย) ใช้ class ของธีมเดิม */
@Component({
  selector: 'app-public-layout',
  changeDetection: ChangeDetectionStrategy.Default,
  imports: [RouterOutlet, RouterLink, CookieBanner],
  templateUrl: './public-layout.html',
  styles: [':host { display: block; }'],
})
export class PublicLayout implements OnInit {
  private readonly api = inject(ApiService);
  private readonly router = inject(Router);
  private readonly auth = inject(AuthService);
  protected readonly notice = inject(NoticeService).current;
  protected readonly company = signal<Company | null>(null);
  protected readonly me = this.auth.me;
  protected readonly menuOpen = signal(false);

  async ngOnInit() {
    this.updateLayout(location.pathname);
    this.router.events.pipe(filter(e => e instanceof NavigationEnd)).subscribe(e => { this.updateLayout((e as NavigationEnd).urlAfterRedirects); void this.auth.refresh(); });
    this.company.set(await this.api.get<Company>('/Home/Contact_GetData'));
    await this.auth.refresh();
    // อัปเดตชื่อผู้ใช้/เมนูทุกครั้งที่เปลี่ยนหน้า (เช่น หลังล็อกอินสำเร็จ)
  }

  /**
   * เว็บเดิมมี 2 layout: _LayoutPage (หน้าแรก/เกี่ยวกับ/ติดต่อ) มีส่วนหัว และเมนูติดด้านบนเมื่อเลื่อนเลยเมนู
   * กับ _LayoutSingle (หน้าสมาชิก/ค้นหาเบี้ย/ซื้อประกัน/ผู้ดูแล) ไม่มีส่วนหัว และเมนูติดด้านบนตลอด (page-script.js)
   */
  protected readonly single = signal(false);
  protected readonly fixed = signal(false);
  private stickPos = 0;
  private static readonly NORMAL_PAGES = new Set(['', 'check-prem', 'about', 'contact']);

  private updateLayout(url: string) {
    const first = url.split(/[?#]/)[0].replace(/^\/+/, '').split('/')[0];
    const single = !PublicLayout.NORMAL_PAGES.has(first);
    this.single.set(single);
    document.body.classList.toggle('body-single', single);
    document.body.classList.toggle('body-normal', !single);
    this.fixed.set(false);
    setTimeout(() => this.onScroll());
  }

  /** เมนูติดด้านบนเมื่อเลื่อนเลยเมนู — เหมือน stickyHeader() ใน Content/theme/js/custom.js เดิม (เฉพาะ _LayoutPage) */
  @HostListener('window:scroll')
  onScroll() {
    if (this.single()) return;
    const el = document.querySelector('.stricky') as HTMLElement | null;
    const next = el?.nextElementSibling as HTMLElement | null;
    if (!el || !next) return;
    // ตำแหน่งที่เริ่มติด: วัดตอนเมนูยังไม่ติด (ตอนติดแล้ว เมนูหลุดจาก flow ทำให้ตำแหน่งเลื่อน)
    if (!this.fixed()) this.stickPos = next.getBoundingClientRect().top + window.scrollY;
    this.fixed.set(window.scrollY > this.stickPos);
  }

  protected logout() { return this.auth.logoutMember(); }
  protected logoutAdmin() { return this.auth.logoutAdmin(); }
}
