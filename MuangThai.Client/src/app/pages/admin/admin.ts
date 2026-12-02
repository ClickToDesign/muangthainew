import { Component, inject, OnInit, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ApiResult, ApiService } from '../../core/api.service';
import { DialogService } from '../../core/dialog.service';
import { SessionService } from '../../core/session.service';

type Tab = 'slide' | 'why' | 'company' | 'news' | 'about';

/** รูปที่เลือกจากเครื่อง → สตริง JSON {"output":{"image":"data:..."}} ตามที่ WebAdmin/News ฝั่งเซิร์ฟเวอร์ (เดิมใช้ Slim cropper) รับ */
async function pictureJson(file: File | null): Promise<string> {
  if (!file) return '';
  const image = await new Promise<string>((ok, fail) => {
    const r = new FileReader();
    r.onload = () => ok(String(r.result));
    r.onerror = () => fail(r.error);
    r.readAsDataURL(file);
  });
  return JSON.stringify({ output: { image } });
}

@Component({
  selector: 'app-admin',
  imports: [FormsModule],
  template: `
    <h2>จัดการเว็บไซต์</h2>
    <nav class="tabs">
      @for (t of tabs; track t.id) { <button type="button" [class.active]="tab() === t.id" (click)="open(t.id)">{{ t.label }}</button> }
      <button type="button" (click)="logout()">ออกจากระบบ</button>
    </nav>

    @switch (tab()) {
      @case ('slide') {
        <table class="grid"><thead><tr><th>#</th><th>หัวข้อ</th><th>รายละเอียด</th><th>รูป</th><th></th></tr></thead><tbody>
          @for (r of rows(); track r['RowID']) {
            <tr><td>{{ r['RowID'] }}</td><td>{{ r['SlideHeadText_1'] }} {{ r['SlideHeadText_2'] }}</td><td>{{ r['SlideDetailText_1'] }} {{ r['SlideDetailText_2'] }}</td>
              <td><img [src]="'/' + r['SlidePic']" height="40" alt="" /></td>
              <td class="actions"><button type="button" (click)="edit(r)">แก้ไข</button><button type="button" class="danger" (click)="del(r['RowID'])">ลบ</button></td></tr>
          }</tbody></table>
        <button type="button" (click)="edit({})">+ เพิ่มสไลด์</button>
      }
      @case ('why') {
        <table class="grid"><thead><tr><th>#</th><th>หัวข้อ</th><th>เนื้อหา</th><th></th></tr></thead><tbody>
          @for (r of rows(); track r['RowID']) {
            <tr><td>{{ r['RowID'] }}</td><td>{{ r['TextHeader'] }}</td><td>{{ r['TextContent'] }}</td>
              <td class="actions"><button type="button" (click)="edit(r)">แก้ไข</button><button type="button" class="danger" (click)="del(r['RowID'])">ลบ</button></td></tr>
          }</tbody></table>
        <button type="button" (click)="edit({})">+ เพิ่มรายการ</button>
      }
      @case ('company') {
        <ul>@for (r of rows(); track r['RowID']) {
          <li><img [src]="'/' + r['LogoPath']" height="40" [alt]="r['CompName']" /> {{ r['CompName'] }}
            <button type="button" class="danger" (click)="del(r['RowID'])">ลบ</button></li> }</ul>
        <label>เพิ่มโลโก้บริษัท <input type="file" accept="image/*" (change)="addCompany($event)" /></label>
      }
      @case ('news') {
        <table class="grid"><thead><tr><th>#</th><th>หัวข้อ</th><th>วันที่</th><th></th></tr></thead><tbody>
          @for (r of rows(); track r['NewsID']) {
            <tr><td>{{ r['NewsID'] }}</td><td>{{ r['NewsHeader'] }}</td><td>{{ r['CreateDate'] }}</td>
              <td class="actions"><button type="button" (click)="edit(r)">แก้ไข</button><button type="button" class="danger" (click)="del(r['NewsID'])">ลบ</button></td></tr>
          }</tbody></table>
        <button type="button" (click)="edit({})">+ เพิ่มข่าว</button>
      }
      @case ('about') {
        @for (r of rows(); track r['RowID']) {
          <section><div [innerHTML]="r['AboutDetail']"></div><button type="button" (click)="edit(r)">แก้ไข</button></section>
        }
      }
    }

    @if (form(); as f) {
      <dialog open class="modal">
        <h3>{{ isNew() ? 'เพิ่มรายการ' : 'แก้ไขรายการ' }}</h3>
        <form (ngSubmit)="save()" class="stack">
          @switch (tab()) {
            @case ('slide') {
              <label>หัวข้อบรรทัด 1 <input name="h1" [(ngModel)]="f['SlideHeadText_1']" /></label>
              <label>หัวข้อบรรทัด 2 <input name="h2" [(ngModel)]="f['SlideHeadText_2']" /></label>
              <label>รายละเอียด 1 <input name="d1" [(ngModel)]="f['SlideDetailText_1']" /></label>
              <label>รายละเอียด 2 <input name="d2" [(ngModel)]="f['SlideDetailText_2']" /></label>
            }
            @case ('why') {
              <label>หัวข้อ <input name="th" [(ngModel)]="f['TextHeader']" /></label>
              <label>เนื้อหา <textarea name="tc" rows="3" [(ngModel)]="f['TextContent']"></textarea></label>
            }
            @case ('news') {
              <label>หัวข้อข่าว <input name="nh" [(ngModel)]="f['NewsHeader']" /></label>
              <label>รายละเอียด (HTML) <textarea name="nd" rows="8" [(ngModel)]="f['NewsDetail']"></textarea></label>
            }
            @case ('about') { <label>รายละเอียด (HTML) <textarea name="ad" rows="10" [(ngModel)]="f['AboutDetail']"></textarea></label> }
          }
          @if (tab() !== 'about') { <label>รูปภาพ <input type="file" accept="image/*" (change)="pic = $any($event.target).files?.[0] ?? null" /></label> }
          <div class="actions"><button type="submit" [disabled]="saving()">{{ saving() ? 'กำลังบันทึก' : 'บันทึก' }}</button>
            <button type="button" (click)="form.set(null)">ยกเลิก</button></div>
        </form>
      </dialog>
    }
  `,
})
export class Admin implements OnInit {
  private readonly api = inject(ApiService);
  private readonly dialog = inject(DialogService);
  private readonly session = inject(SessionService);

  readonly tabs: { id: Tab; label: string }[] = [
    { id: 'slide', label: 'สไลด์หน้าแรก' }, { id: 'why', label: 'ทำไมต้องเรา' }, { id: 'company', label: 'บริษัทประกัน' },
    { id: 'news', label: 'ข่าวสาร' }, { id: 'about', label: 'เกี่ยวกับเรา' },
  ];
  readonly tab = signal<Tab>('slide');
  readonly rows = signal<Record<string, any>[]>([]);
  readonly form = signal<Record<string, any> | null>(null);
  readonly isNew = signal(false);
  readonly saving = signal(false);
  pic: File | null = null;

  ngOnInit() { return this.load(); }
  open(t: Tab) { this.tab.set(t); this.form.set(null); return this.load(); }

  private async load() {
    const urls: Record<Tab, [string, Record<string, string | number>?]> = {
      slide: ['/Data/GetSlideHome'], why: ['/Data/GetWhyMakeContent'], company: ['/Data/GetInsCompany'],
      news: ['/News/News_GetData', { pageSize: 100, pageNumber: 1 }], about: ['/Home/About_GetData'],
    };
    const [url, params] = urls[this.tab()];
    const res = await this.api.get<any>(url, params);
    this.rows.set(Array.isArray(res) ? res : (res.Data ?? []));
  }

  edit(r: Record<string, any>) { this.isNew.set(!Object.keys(r).length); this.pic = null; this.form.set({ ...r }); }

  async save() {
    const f = this.form()!;
    this.saving.set(true);
    try {
      const picture = await pictureJson(this.pic);
      const type = this.isNew() ? 'add' : 'edit';
      let res: ApiResult;
      switch (this.tab()) {
        case 'slide':
          res = await this.api.post('/WebAdmin/SlideHome_Submit', { formType: type, rowID: f['RowID'] ?? 0, headText1: f['SlideHeadText_1'] ?? '', headText2: f['SlideHeadText_2'] ?? '', detailText1: f['SlideDetailText_1'] ?? '', detailText2: f['SlideDetailText_2'] ?? '', picture }); break;
        case 'why':
          res = await this.api.post('/WebAdmin/WhyMake_ContentSubmit', { formType: type, rowID: f['RowID'] ?? 0, textHeader: f['TextHeader'] ?? '', textContent: f['TextContent'] ?? '', picture }); break;
        case 'news':
          res = await this.api.post('/News/NewsForm_Submit', { formType: type, newsID: f['NewsID'] ?? 0, newsHeader: f['NewsHeader'] ?? '', newsDetail: f['NewsDetail'] ?? '', picture }); break;
        default:
          res = await this.api.post('/Home/About_Submit', { rowID: f['RowID'], aboutDetail: f['AboutDetail'] });
      }
      if (!this.session.check(res)) return;
      if (res.Action) { this.form.set(null); await this.dialog.success('บันทึกข้อมูลเรียบร้อยแล้ว'); await this.load(); }
      else await this.dialog.error(res.Message ?? 'บันทึกไม่สำเร็จ');
    } finally { this.saving.set(false); }
  }

  async addCompany(ev: Event) {
    const input = ev.target as HTMLInputElement;
    const picture = await pictureJson(input.files?.[0] ?? null);
    if (!picture) return;
    const res = await this.api.post<ApiResult>('/WebAdmin/InsureCompany_Submit', { picture });
    input.value = '';
    if (res.Action) await this.load(); else await this.dialog.error(res.Message ?? 'บันทึกไม่สำเร็จ');
  }

  async del(id: number) {
    if (!(await this.dialog.confirm('ยืนยันการลบข้อมูล', 'คุณต้องการลบรายการที่เลือกใช่หรือไม่ ?'))) return;
    const map: Record<string, string> = {
      slide: '/WebAdmin/SlideHome_Delete', why: '/WebAdmin/WhyMake_ContentDel', company: '/WebAdmin/InsureCompany_Delete', news: '/News/News_Delete',
    };
    const res = await this.api.post<ApiResult>(map[this.tab()], { row: id });
    if (!this.session.check(res)) return;
    if (res.Action) await this.load(); else await this.dialog.error(res.Message ?? 'ลบไม่สำเร็จ');
  }

  async logout() { await this.api.get('/WebAdmin/Logout'); location.href = '/admin-login'; }
}
