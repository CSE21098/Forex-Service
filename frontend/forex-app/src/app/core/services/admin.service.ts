import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { environment } from '../../../environments/environment';
import { ExchangeRate, UpsertRateDto } from '../models/currency';

export interface EarningsSummary { totalEarnings: number; totalTransactions: number; totalVolume: number; averageFee: number; }
export interface EarningsByDay   { date: string; totalFees: number; transactionCount: number; }
export interface EarningsByMonth { year: number; month: number; totalFees: number; transactionCount: number; }
export interface EarningsByYear  { year: number; totalFees: number; transactionCount: number; }
export interface TopCurrencyPair { fromCurrency: string; toCurrency: string; transactionCount: number; totalVolume: number; }
export interface TopUser         { userId: number; fullName: string; email: string; transactionCount: number; totalVolume: number; totalFeesPaid: number; }
export interface AdminDashboard  { summary: EarningsSummary; last30Days: EarningsByDay[]; topPairs: TopCurrencyPair[]; topUsers: TopUser[]; }

@Injectable({ providedIn: 'root' })
export class AdminService {
  private readonly base = `${environment.apiUrl}/admin`;
  constructor(private http: HttpClient) {}
  getDashboard() {
    return this.http.get<AdminDashboard>(`${this.base}/dashboard`);
  }

  getSummary(from?: string, to?: string) {
    let params = new HttpParams();
    if (from) params = params.set('from', from);
    if (to)   params = params.set('to', to);
    return this.http.get<EarningsSummary>(`${this.base}/reports/summary`, { params });
  }
  
  getDailyEarnings(days = 30) {
    return this.http.get<EarningsByDay[]>(`${this.base}/reports/earnings/daily`, { params: { days } });
  }
  
  getMonthlyEarnings(months = 12) {
    return this.http.get<EarningsByMonth[]>(`${this.base}/reports/earnings/monthly`, { params: { months } });
  }
  
  getYearlyEarnings() {
    return this.http.get<EarningsByYear[]>(`${this.base}/reports/earnings/yearly`);
  }
  
  getTopPairs(top = 5) {
    return this.http.get<TopCurrencyPair[]>(`${this.base}/reports/top-pairs`, { params: { top } });
  }
  
  getTopUsers(top = 10) {
    return this.http.get<TopUser[]>(`${this.base}/reports/top-users`, { params: { top } });
  }
  
  getRatesByDate(date: string) {
    return this.http.get<ExchangeRate[]>(`${this.base}/rates`, { params: { date } });
  }
  
  upsertRate(dto: UpsertRateDto) {
    return this.http.post<ExchangeRate>(`${this.base}/rates`, dto);
  }
}
