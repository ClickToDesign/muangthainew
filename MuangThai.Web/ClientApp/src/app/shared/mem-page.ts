import { ChangeDetectionStrategy, Component, inject, input } from '@angular/core';
import { AuthService } from '../core/auth.service';

/**
 * โครงหน้าสมาชิก/ทั่วไปแบบเดียวกับ Views/Member/*.cshtml เดิม:
 * div.page-memlogin > section.container-fluid > div.container (เลขเวอร์ชันชิดขวา, หัวเรื่องมีไอคอน)
 */
@Component({
  selector: 'app-mem-page',
  changeDetection: ChangeDetectionStrategy.Default,
  template: `
    <div class="page-memlogin">
      <section class="container-fluid">
        <div class="container">
          <div><small class="pull-right">{{ auth.me().Version }}</small></div>
          <div class="row">
            <div class="col-sm-12">
              <p></p>
              @if (title()) { <div class="row"><div class="col-sm-8"><h3 class="text-blue"><i class="fa" [class]="icon()"></i> {{ title() }}</h3></div><div class="col-sm-4"></div></div> }
              <ng-content />
            </div>
          </div>
        </div>
      </section>
    </div>`,
})
export class MemPage {
  protected readonly auth = inject(AuthService);
  readonly title = input<string>('');
  readonly icon = input<string>('fa-tasks');
}
