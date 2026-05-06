import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { environment } from '../../../environments/environment';
import { SendMoneyDto, FeePreviewRequest, FeePreviewResponse, Transaction, TransactionFilter, PagedResult } from '../models/transaction';

@Injectable({ providedIn: 'root' })
export class TransactionService {
  private readonly base = `${environment.apiUrl}/transaction`;

  constructor(private http: HttpClient) {}

  preview(dto: FeePreviewRequest) {
    return this.http.post<FeePreviewResponse>(`${this.base}/preview`, dto);
  }

  send(dto: SendMoneyDto) {
    return this.http.post<Transaction>(`${this.base}/send`, dto);
  }

  getHistory(filter: TransactionFilter = {}) {
    let params = new HttpParams();
    Object.entries(filter).forEach(([k, v]) => { if (v !== undefined && v !== '') params = params.set(k, v); });
    return this.http.get<PagedResult<Transaction>>(this.base, { params });
  }

  getById(id: number) {
    return this.http.get<Transaction>(`${this.base}/${id}`);
  }

  downloadPdf(id: number) {
    return this.http.get(`${this.base}/${id}/pdf`, { responseType: 'blob' });
  }
}
