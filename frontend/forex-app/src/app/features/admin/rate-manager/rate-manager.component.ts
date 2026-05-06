import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink, RouterLinkActive } from '@angular/router';
import { AdminService } from '../../../core/services/admin.service';
import { CurrencyService } from '../../../core/services/currency.service';
import { ExchangeRate } from '../../../core/models/currency';
import { Currency } from '../../../core/models/currency';
import { SpinnerComponent } from '../../../shared/components/spinner/spinner.component';
import { CurrencyFormatPipe } from '../../../shared/pipes/currency-format.pipe';

@Component({
  selector: 'app-rate-manager',
  standalone: true,
  imports: [FormsModule, RouterLink, RouterLinkActive, SpinnerComponent, CurrencyFormatPipe],
  templateUrl: './rate-manager.component.html',
  styleUrl: './rate-manager.component.css'
})
export class RateManagerComponent implements OnInit {
  currencies: Currency[] = [];
  rates: ExchangeRate[] = [];
  loading = false;
  saving = false;
  successMsg = '';
  errorMsg = '';

  selectedDate = new Date().toISOString().split('T')[0];

  // Add / edit form
  form = { fromCurrencyCode: '', toCurrencyCode: '', rate: null as number | null, date: this.selectedDate };
  editingId: number | null = null;

  constructor(
    private adminService: AdminService,
    private currencyService: CurrencyService,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit() {
    this.currencyService.getCurrencies().subscribe({
      next: c => { this.currencies = c; this.cdr.detectChanges(); }
    });
    this.loadRates();
  }

  loadRates() {
    this.loading = true;
    this.successMsg = '';
    this.errorMsg = '';
    this.adminService.getRatesByDate(this.selectedDate).subscribe({
      next: r => { this.rates = r; this.loading = false; this.cdr.detectChanges(); },
      error: () => { this.loading = false; this.cdr.detectChanges(); }
    });
  }

  startEdit(r: ExchangeRate) {
    this.editingId = r.id;
    this.form = { fromCurrencyCode: r.fromCurrency, toCurrencyCode: r.toCurrency, rate: r.rate, date: r.date };
    this.cdr.detectChanges();
  }

  cancelEdit() {
    this.editingId = null;
    this.resetForm();
  }

  resetForm() {
    this.form = { fromCurrencyCode: '', toCurrencyCode: '', rate: null, date: this.selectedDate };
    this.editingId = null;
  }

  onSave() {
    if (!this.form.fromCurrencyCode || !this.form.toCurrencyCode || !this.form.rate) return;
    this.saving = true;
    this.successMsg = '';
    this.errorMsg = '';
    this.adminService.upsertRate({
      fromCurrencyCode: this.form.fromCurrencyCode,
      toCurrencyCode: this.form.toCurrencyCode,
      rate: this.form.rate,
      date: this.form.date
    }).subscribe({
      next: () => {
        this.successMsg = 'Rate saved successfully.';
        this.saving = false;
        this.resetForm();
        this.loadRates();
      },
      error: () => {
        this.errorMsg = 'Failed to save rate.';
        this.saving = false;
        this.cdr.detectChanges();
      }
    });
  }
}
