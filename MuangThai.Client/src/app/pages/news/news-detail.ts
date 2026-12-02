import { Component, inject, input, OnInit, signal } from '@angular/core';
import { ApiService } from '../../core/api.service';

interface NewsDetailData { NewsID: number; NewsHeader: string; NewsDetail: string; NewsPic: string; CreateDate: string; }

@Component({
  selector: 'app-news-detail',
  template: `
    @if (n(); as d) {
      <article>
        <h2>{{ d.NewsHeader }}</h2><small>{{ d.CreateDate }}</small>
        @if (d.NewsPic) { <img [src]="'/' + d.NewsPic" [alt]="d.NewsHeader" style="max-width:100%" /> }
        <div [innerHTML]="d.NewsDetail"></div>
      </article>
    } @else { <p>กำลังโหลด ...</p> }
  `,
})
export class NewsDetail implements OnInit {
  private readonly api = inject(ApiService);
  readonly id = input.required<string>();
  readonly n = signal<NewsDetailData | null>(null);
  async ngOnInit() { this.n.set(await this.api.get<NewsDetailData>('/News/News_GetDetail', { id: this.id() })); }
}
