import { DecimalPipe } from '@angular/common';
import { ChangeDetectionStrategy, Component, inject, input, OnInit, signal } from '@angular/core';
import { ApiService } from '../../core/api.service';

interface Bank { AccountNo: string; AccountName: string; BankName: string; BankBranch: string; LogoPath: string; }
interface PayInfo { PayFax: string; PayEmail: string; LineID: string; }

/** หน้า "ช่องทางการชำระเงิน" — โครงเดียวกับ Views/CheckCar/Payment.cshtml เดิม */
@Component({
  selector: 'app-payment',
  changeDetection: ChangeDetectionStrategy.Default,
  imports: [DecimalPipe],
  template: `
    <div class="page-payment">
      <div class="container-fluid"><div class="container">
        <div class="pol-box">
          @if (pkg(); as p) {
            <div class="row"><div class="col-md-12">
              <h3>รถ <strong class="text-green">{{ carBrand() }} {{ carModel() }}</strong> ปี&nbsp;{{ carYear() }}</h3>
              <h5>{{ p['WorkShop'] }}, ทุนประกัน {{ num(p['ODSI_PerTime']) | number: '1.0-0' }} บาท, ความเสียหายต่อทรัพย์สิน {{ num(p['TPPD']) | number: '1.0-0' }} บาท</h5>
              <h3>รวมเบี้ยประกันภัย <span class="text-yellow"><strong>{{ num(p['NetPremium']) | number: '1.2-2' }}</strong></span> บาท</h3>
            </div></div>
          }
          <h2 class="text-blue">ช่องทางการชำระเงิน</h2>
          <table class="table table-striped">
            <thead><tr><th colspan="2">ธนาคาร</th><th>สาขา</th><th>เลขบัญชี</th><th>ชื่อบัญชี</th></tr></thead>
            <tbody>
              @for (b of banks(); track b.AccountNo) {
                <tr>
                  <td>@if (b.LogoPath) { <img [src]="b.LogoPath" style="height:30px" alt=""> }</td>
                  <td>{{ b.BankName }}</td><td>{{ b.BankBranch }}</td><td>{{ b.AccountNo }}</td><td>{{ b.AccountName }}</td>
                </tr>
              }
            </tbody>
          </table>
          <p>&nbsp;</p>
          <h3 class="text-green">เมื่อชำระเรียบร้อยแล้วให้ท่านส่งหลักฐานการชำระเงินมาที่</h3>
          <h4><i class="fa fa-fax"></i> แฟกซ์ : {{ pay()?.PayFax }}</h4>
          <h4><i class="fa fa-send-o"></i> อีเมล์ : {{ pay()?.PayEmail }}</h4>
          <h4><i class="fa fa-mobile"></i> Lind ID : {{ pay()?.LineID }}</h4>
        </div>
        <p>&nbsp;</p>
      </div></div>
    </div>
  `,
})
export class Payment implements OnInit {
  private readonly api = inject(ApiService);
  readonly carBrand = input<string>();
  readonly carModel = input<string>();
  readonly carYear = input<string>();
  readonly key = input<string>();
  readonly banks = signal<Bank[]>([]);
  readonly pay = signal<PayInfo | null>(null);
  readonly pkg = signal<Record<string, unknown> | null>(null);

  num(v: unknown) { return Number(v ?? 0); }

  async ngOnInit() {
    if (this.key() !== undefined) {
      const res = await this.api.post<{ Package?: Record<string, unknown> }>('/CheckCar/BuyInsure_GetData', {
        jobType: '1', carBrand: this.carBrand(), carModel: this.carModel(), carYrar: this.carYear(), carYear: this.carYear(), engineSize: '', id: this.key(), quotationNo: '',
      });
      this.pkg.set(res.Package ?? null);
    }
    const res = await this.api.get<{ Bank: Bank[]; Pay: PayInfo }>('/Data/GetBank');
    this.banks.set(res.Bank ?? []);
    this.pay.set(res.Pay ?? null);
  }
}
