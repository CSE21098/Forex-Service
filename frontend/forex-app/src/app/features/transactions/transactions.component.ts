import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { DatePipe } from '@angular/common';
import { TransactionService } from '../../core/services/transaction.service';
import { CurrencyService } from '../../core/services/currency.service';
import { Transaction, TransactionFilter, PagedResult } from '../../core/models/transaction';
import { Currency } from '../../core/models/currency';
import { CurrencyFormatPipe } from '../../shared/pipes/currency-format.pipe';
import { SpinnerComponent } from '../../shared/components/spinner/spinner.component';
import { PaginationComponent } from '../../shared/components/pagination/pagination.component';

@Component({
  selector: 'app-transactions',
  standalone: true,
  imports: [FormsModule, DatePipe, CurrencyFormatPipe, SpinnerComponent, PaginationComponent],
  templateUrl: './transactions.component.html',
  styleUrl: './transactions.component.css'
})
export class TransactionsComponent implements OnInit {
  currencies: Currency[] = [];
  result: PagedResult<Transaction> | null = null;
  loading = true;
  downloadingId: number | null = null;

  filter: TransactionFilter = {
    page: 1,
    pageSize: 10,
    sortBy: 'createdAt',
    sortDir: 'desc'
  };

  selected: Transaction | null = null;

  readonly statuses = ['', 'Pending', 'Completed', 'Failed', 'Cancelled'];

  constructor(
    private transactionService: TransactionService,
    private currencyService: CurrencyService,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit() {
    this.currencyService.getCurrencies().subscribe({
      next: c => { this.currencies = c; this.cdr.detectChanges(); }
    });
    this.load();
  }

  load() {
    this.loading = true;
    this.transactionService.getHistory(this.filter).subscribe({
      next: r => { this.result = r; this.loading = false; this.cdr.detectChanges(); },
      error: () => { this.loading = false; this.cdr.detectChanges(); }
    });
  }

  onSearch() {
    this.filter.page = 1;
    this.load();
  }

  onReset() {
    this.filter = { page: 1, pageSize: 10, sortBy: 'createdAt', sortDir: 'desc' };
    this.load();
  }

  onSort(col: string) {
    if (this.filter.sortBy === col) {
      this.filter.sortDir = this.filter.sortDir === 'asc' ? 'desc' : 'asc';
    } else {
      this.filter.sortBy = col;
      this.filter.sortDir = 'desc';
    }
    this.filter.page = 1;
    this.load();
  }

  onPage(p: number) {
    this.filter.page = p;
    this.load();
  }

  sortIcon(col: string): string {
    if (this.filter.sortBy !== col) return '↕';
    return this.filter.sortDir === 'asc' ? '↑' : '↓';
  }

  openDetail(t: Transaction) {
    this.selected = t;
    this.cdr.detectChanges();
  }

  closeDetail() {
    this.selected = null;
    this.cdr.detectChanges();
  }

  downloadPdf(id: number) {
    this.downloadingId = id;
    this.transactionService.downloadPdf(id).subscribe({
      next: blob => {
        const url = URL.createObjectURL(blob);
        const a = document.createElement('a');
        a.href = url;
        a.download = `receipt-${id}.pdf`;
        document.body.appendChild(a);
        a.click();
        document.body.removeChild(a);
        URL.revokeObjectURL(url);
        this.downloadingId = null;
        this.cdr.detectChanges();
      },
      error: () => { this.downloadingId = null; this.cdr.detectChanges(); }
    });
  }

  statusClass(status: string): string {
    return ({ Completed: 'bg-success', Pending: 'bg-warning text-dark', Failed: 'bg-danger', Cancelled: 'bg-secondary' } as Record<string, string>)[status] ?? 'bg-secondary';
  }
}
