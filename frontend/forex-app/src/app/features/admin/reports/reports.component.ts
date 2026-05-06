import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink, RouterLinkActive } from '@angular/router';
import { BaseChartDirective } from 'ng2-charts';
import { ChartConfiguration, ChartData } from 'chart.js';
import {
  AdminService, EarningsSummary, EarningsByDay,
  EarningsByMonth, TopCurrencyPair, TopUser
} from '../../../core/services/admin.service';
import { SpinnerComponent } from '../../../shared/components/spinner/spinner.component';
import { CurrencyFormatPipe } from '../../../shared/pipes/currency-format.pipe';

@Component({
  selector: 'app-reports',
  standalone: true,
  imports: [FormsModule, RouterLink, RouterLinkActive, BaseChartDirective, SpinnerComponent, CurrencyFormatPipe],
  templateUrl: './reports.component.html',
  styleUrl: './reports.component.css'
})
export class ReportsComponent implements OnInit {
  loading = true;
  summary: EarningsSummary | null = null;
  topUsers: TopUser[] = [];

  // Daily bar chart
  dailyChartData: ChartData<'bar'> = { labels: [], datasets: [] };
  dailyChartOptions: ChartConfiguration<'bar'>['options'] = {
    responsive: true,
    plugins: { legend: { display: false } },
    scales: { y: { beginAtZero: true } }
  };

  // Monthly line chart
  monthlyChartData: ChartData<'line'> = { labels: [], datasets: [] };
  monthlyChartOptions: ChartConfiguration<'line'>['options'] = {
    responsive: true,
    plugins: { legend: { display: false } },
    scales: { y: { beginAtZero: true } }
  };

  // Top pairs doughnut
  pairsChartData: ChartData<'doughnut'> = { labels: [], datasets: [] };
  pairsChartOptions: ChartConfiguration<'doughnut'>['options'] = {
    responsive: true,
    plugins: { legend: { position: 'right' } }
  };

  constructor(private adminService: AdminService, private cdr: ChangeDetectorRef) {}

  ngOnInit() {
    this.adminService.getDashboard().subscribe({
      next: d => {
        this.summary = d.summary;
        this.topUsers = d.topUsers;
        this.buildDailyChart(d.last30Days);
        this.buildPairsChart(d.topPairs);
        this.loading = false;
        this.cdr.detectChanges();
      },
      error: () => { this.loading = false; this.cdr.detectChanges(); }
    });

    this.adminService.getMonthlyEarnings(12).subscribe({
      next: data => { this.buildMonthlyChart(data); this.cdr.detectChanges(); }
    });
  }

  private buildDailyChart(data: EarningsByDay[]) {
    this.dailyChartData = {
      labels: data.map(d => d.date),
      datasets: [{
        data: data.map(d => d.totalFees),
        label: 'Daily Fees',
        backgroundColor: 'rgba(13,110,253,0.7)',
        borderColor: '#0d6efd',
        borderWidth: 1
      }]
    };
  }

  private buildMonthlyChart(data: EarningsByMonth[]) {
    const monthNames = ['Jan','Feb','Mar','Apr','May','Jun','Jul','Aug','Sep','Oct','Nov','Dec'];
    this.monthlyChartData = {
      labels: data.map(d => `${monthNames[d.month - 1]} ${d.year}`),
      datasets: [{
        data: data.map(d => d.totalFees),
        label: 'Monthly Fees',
        borderColor: '#198754',
        backgroundColor: 'rgba(25,135,84,0.1)',
        fill: true,
        tension: 0.3,
        pointRadius: 4
      }]
    };
  }

  private buildPairsChart(data: TopCurrencyPair[]) {
    const colors = ['#0d6efd','#198754','#ffc107','#dc3545','#6f42c1'];
    this.pairsChartData = {
      labels: data.map(p => `${p.fromCurrency}→${p.toCurrency}`),
      datasets: [{
        data: data.map(p => p.transactionCount),
        backgroundColor: colors,
        hoverOffset: 6
      }]
    };
  }
}
