import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface TransactionRequest {
  upiId: string;
  amount: number;
  note: string;
  deviceId: string;
  city: string;
}

export interface TransactionResponse {
  id: string;
  upiId: string;
  amount: number;
  note: string;
  decision: 'Fraud' | 'Safe';
  probability: number;
  reasons: string[];
  createdAt: string;
}

@Injectable({
  providedIn: 'root'
})
export class TransactionService {
  private baseUrl = 'http://localhost:5000/api/transactions';

  constructor(private http: HttpClient) {}

  submitPayment(payload: TransactionRequest): Observable<TransactionResponse> {
    return this.http.post<TransactionResponse>(`${this.baseUrl}`, payload);
  }

  getHistory(): Observable<TransactionResponse[]> {
    return this.http.get<TransactionResponse[]>(this.baseUrl);
  }
}
