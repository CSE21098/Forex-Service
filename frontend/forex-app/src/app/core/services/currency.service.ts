import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { environment } from '../../../environments/environment';
import { Currency, ExchangeRate, ConvertRequest, ConvertResponse, HistoricalRate, UpsertRateDto } from '../models/currency';

@Injectable({ providedIn: 'root' })
export class CurrencyService {
  private readonly base = `${environment.apiUrl}/currency`;

  constructor(private http: HttpClient) {}

  getCurrencies() {
    return this.http.get<Currency[]>(this.base);
  }

  getLatestRates() {
    return this.http.get<ExchangeRate[]>(`${this.base}/rates/latest`);
  }

  getRatesByDate(date: string) {
    return this.http.get<ExchangeRate[]>(`${this.base}/rates`, { params: { date } });
  }

  convert(dto: ConvertRequest) {
    return this.http.post<ConvertResponse>(`${this.base}/convert`, dto);
  }

  getHistorical(from: string, to: string, days = 30) {
    const params = new HttpParams().set('from', from).set('to', to).set('days', days);
    return this.http.get<HistoricalRate[]>(`${this.base}/historical`, { params });
  }

  upsertRate(dto: UpsertRateDto) {
    return this.http.post<ExchangeRate>(`${this.base}/rates`, dto);
  }
}
