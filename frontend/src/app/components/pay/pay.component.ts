import { Component } from '@angular/core';
import { Router } from '@angular/router';
import { TransactionService } from '../../services/transaction.service';

@Component({
  selector: 'app-pay',
  templateUrl: './pay.component.html'
})
export class PayComponent {
  upiId = '';
  amount = 0;
  note = '';
  city = 'Bengaluru';
  isLoading = false;
  errorMessage = '';

  constructor(private transactionService: TransactionService, private router: Router) {}

  submitPayment(): void {
    this.errorMessage = '';
    this.isLoading = true;
    const deviceId = this.ensureDeviceId();
    this.transactionService
      .submitPayment({
        upiId: this.upiId,
        amount: this.amount,
        note: this.note,
        deviceId,
        city: this.city
      })
      .subscribe({
        next: (response) => {
          this.isLoading = false;
          sessionStorage.setItem('lastResult', JSON.stringify(response));
          this.router.navigate(['/result']);
        },
        error: (err) => {
          this.isLoading = false;
          this.errorMessage = err?.error?.message || 'Payment failed. Try again.';
        }
      });
  }

  private ensureDeviceId(): string {
    const existing = localStorage.getItem('deviceId');
    if (existing) {
      return existing;
    }
    const generated = `dev-${Math.random().toString(36).substring(2, 10)}`;
    localStorage.setItem('deviceId', generated);
    return generated;
  }
}
