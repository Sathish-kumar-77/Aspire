import { Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { TransactionResponse } from '../../services/transaction.service';

@Component({
  selector: 'app-result',
  templateUrl: './result.component.html'
})
export class ResultComponent implements OnInit {
  result: TransactionResponse | null = null;

  constructor(private router: Router) {}

  ngOnInit(): void {
    const raw = sessionStorage.getItem('lastResult');
    if (raw) {
      this.result = JSON.parse(raw) as TransactionResponse;
    } else {
      this.router.navigate(['/home']);
    }
  }
}
