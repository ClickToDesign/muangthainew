import { Component, inject, OnInit, signal } from '@angular/core';
import { NavigationEnd, Router, RouterLink, RouterOutlet } from '@angular/router';
import { filter } from 'rxjs';
import { ApiService } from './core/api.service';
import { NoticeService } from './core/notice.service';

interface Company { CompName: string; Address_1: string; Address_2: string; Telephone: string; Email: string; OfficeTime_1: string; OfficeTime_2: string; }
interface Me { IsMember: boolean; IsWebAdmin: boolean; FullName: string; Version: string; }

/** โครงหน้า (ส่วนหัว/เมนู/ส่วนท้าย) ใช้ class ของธีมเดิม เพื่อให้หน้าตาเหมือนหน้า Razor เดิม */
@Component({
  selector: 'app-root',
  imports: [RouterOutlet, RouterLink],
  templateUrl: './app.html',
  styleUrl: './app.scss',
})
export class App implements OnInit {
  private readonly api = inject(ApiService);
  private readonly router = inject(Router);
  protected readonly notice = inject(NoticeService).current;
  protected readonly company = signal<Company | null>(null);
  protected readonly me = signal<Me>({ IsMember: false, IsWebAdmin: false, FullName: '', Version: '' });

  async ngOnInit() {
    this.company.set(await this.api.get<Company>('/Home/Contact_GetData'));
    await this.refreshMe();
    // อัปเดตชื่อผู้ใช้/เมนูทุกครั้งที่เปลี่ยนหน้า (เช่น หลังล็อกอินสำเร็จ)
    this.router.events.pipe(filter(e => e instanceof NavigationEnd)).subscribe(() => void this.refreshMe());
  }

  private async refreshMe() { this.me.set(await this.api.get<Me>('/Member/Session_Info')); }

  protected async logout() {
    await this.api.get('/Member/Logout');
    location.href = '/app/login';
  }
}
