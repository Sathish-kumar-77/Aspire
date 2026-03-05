import { Component, OnInit } from '@angular/core';
import { TransactionService, TransactionResponse } from '../../services/transaction.service';

@Component({
  selector: 'app-history',
  templateUrl: './history.component.html'
})
export class HistoryComponent implements OnInit {
  transactions: TransactionResponse[] = [];
  isLoading = false;

  constructor(private transactionService: TransactionService) {}

  ngOnInit(): void {
    this.isLoading = true;
    this.transactionService.getHistory().subscribe({
      next: (data) => {
        this.transactions = data;
        this.isLoading = false;
      },
      error: () => {
        this.isLoading = false;
      }
    });
  }
}
