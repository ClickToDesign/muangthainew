import { Component, inject, OnInit, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { ApiResult, ApiService } from '../../core/api.service';

interface NewsItem { NewsID: number; NewsHeader: string; NewsPic: string; CreateDate: string; }

@Component({
  selector: 'app-news-list',
  imports: [RouterLink],
  template: `
    <h2>ข่าวสาร</h2>
    @for (n of items(); track $index) {
      <article>
        @if (n.NewsPic) { <img [src]="'/' + n.NewsPic" [alt]="n.NewsHeader" width="240" /> }
        <h3>{{ n.NewsHeader }}</h3><small>{{ n.CreateDate }}</small>
        <a [routerLink]="['/news', n.NewsID]">อ่านต่อ</a>
      </article>
    } @empty {
      <p>ไม่มีข่าว</p>
    }
    <nav>
      <button (click)="go(page() - 1)" [disabled]="page() <= 1">ก่อนหน้า</button>
      <span>หน้า {{ page() }} / {{ pages() }}</span>
      <button (click)="go(page() + 1)" [disabled]="page() >= pages()">ถัดไป</button>
    </nav>
  `,
})
export class NewsList implements OnInit {
  private readonly api = inject(ApiService);
  readonly pageSize = 10;
  readonly page = signal(1);
  readonly total = signal(0);
  readonly items = signal<NewsItem[]>([]);
  pages = () => Math.max(1, Math.ceil(this.total() / this.pageSize));

  ngOnInit() { return this.load(); }

  async go(p: number) { this.page.set(p); await this.load(); }

  private async load() {
    const res = await this.api.get<ApiResult<NewsItem[]>>('/News/News_GetData', { pageSize: this.pageSize, pageNumber: this.page() });
    this.items.set(res.Data ?? []);
    this.total.set(res.TotalCount ?? 0);
  }
}
