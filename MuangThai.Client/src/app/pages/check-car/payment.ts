import { Component, inject, OnInit, signal } from '@angular/core';
import { ApiService } from '../../core/api.service';

interface Bank { AccountNo: string; AccountName: string; BankName: string; BranchName?: string; }

@Component({
  selector: 'app-payment',
  template: `
    <h2>ช่องทางการชำระเงิน</h2>
    <table class="grid">
      <thead><tr><th>ธนาคาร</th><th>ชื่อบัญชี</th><th>เลขที่บัญชี</th></tr></thead>
      <tbody>
        @for (b of banks(); track b.AccountNo) { <tr><td>{{ b.BankName }}</td><td>{{ b.AccountName }}</td><td>{{ b.AccountNo }}</td></tr> }
        @empty { <tr><td colspan="3">ไม่มีข้อมูล</td></tr> }
      </tbody>
    </table>
    @if (pay()) { <p>{{ pay() }}</p> }
  `,
})
export class Payment implements OnInit {
  private readonly api = inject(ApiService);
  readonly banks = signal<Bank[]>([]);
  readonly pay = signal('');

  async ngOnInit() {
    const res = await this.api.get<{ Bank: Bank[]; Pay?: string }>('/Data/GetBank');
    this.banks.set(res.Bank ?? []);
    this.pay.set(typeof res.Pay === 'string' ? res.Pay : '');
  }
}
