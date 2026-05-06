import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { BaseChartDirective } from 'ng2-charts';
import { ChartConfiguration, ChartData } from 'chart.js';
import { CurrencyService } from '../../core/services/currency.service';
import { AuthService } from '../../core/services/auth.service';
import { Currency, ExchangeRate, ConvertResponse, HistoricalRate } from '../../core/models/currency';
import { SpinnerComponent } from '../../shared/components/spinner/spinner.component';
import { CurrencyFormatPipe } from '../../shared/pipes/currency-format.pipe';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [FormsModule, BaseChartDirective, SpinnerComponent, CurrencyFormatPipe],
  templateUrl: './dashboard.component.html',
  styleUrl: './dashboard.component.css'
})
export class DashboardComponent implements OnInit {
  currencies: Currency[] = [];
  rates: ExchangeRate[] = [];
  loadingRates = true;

  // Converter
  fromCode = 'USD';
  toCode = 'EUR';
  amount = 100;
  convertResult: ConvertResponse | null = null;
  converting = false;
  convertError = '';

  // Chart
  chartFrom = 'USD';
  chartTo = 'EUR';
  chartDays = 30;
  loadingChart = false;

  lineChartData: ChartData<'line'> = { labels: [], datasets: [] };
  lineChartOptions: ChartConfiguration<'line'>['options'] = {
    responsive: true,
    plugins: { legend: { display: true } },
    scales: { y: { beginAtZero: false } }
  };

  readonly displayPairs = [
    { from: 'USD', to: 'EUR' },
    { from: 'USD', to: 'GBP' },
    { from: 'USD', to: 'JPY' },
    { from: 'USD', to: 'INR' },
    { from: 'USD', to: 'AUD' }
  ];

  constructor(
    public auth: AuthService,
    private currencyService: CurrencyService,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit() {
    this.currencyService.getCurrencies().subscribe({
      next: c => { this.currencies = c; this.cdr.detectChanges(); }
    });
    this.loadRates();
    this.loadChart();
  }

  loadRates() {
    this.loadingRates = true;
    this.currencyService.getLatestRates().subscribe({
      next: r => { this.rates = r; this.loadingRates = false; this.cdr.detectChanges(); },
      error: () => { this.loadingRates = false; this.cdr.detectChanges(); }
    });
  }

  getRate(from: string, to: string): number | null {
    return this.rates.find(r => r.fromCurrency === from && r.toCurrency === to)?.rate ?? null;
  }

  onConvert() {
    this.converting = true;
    this.convertError = '';
    this.convertResult = null;
    this.currencyService.convert({ fromCurrencyCode: this.fromCode, toCurrencyCode: this.toCode, amount: this.amount }).subscribe({
      next: r => { this.convertResult = r; this.converting = false; this.cdr.detectChanges(); },
      error: () => { this.convertError = 'Conversion failed. No rate available.'; this.converting = false; this.cdr.detectChanges(); }
    });
  }

  loadChart() {
    this.loadingChart = true;
    this.currencyService.getHistorical(this.chartFrom, this.chartTo, this.chartDays).subscribe({
      next: (data: HistoricalRate[]) => {
        this.lineChartData = {
          labels: data.map(d => d.date),
          datasets: [{
            data: data.map(d => d.rate),
            label: `${this.chartFrom} → ${this.chartTo}`,
            borderColor: '#0d6efd',
            backgroundColor: 'rgba(13,110,253,0.1)',
            fill: true,
            tension: 0.3,
            pointRadius: 3
          }]
        };
        this.loadingChart = false;
        this.cdr.detectChanges();
      },
      error: () => { this.loadingChart = false; this.cdr.detectChanges(); }
    });
  }
}
