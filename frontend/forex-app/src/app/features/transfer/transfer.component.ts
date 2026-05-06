import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { CurrencyService } from '../../core/services/currency.service';
import { TransactionService } from '../../core/services/transaction.service';
import { Currency } from '../../core/models/currency';
import { FeePreviewResponse, Transaction } from '../../core/models/transaction';
import { CurrencyFormatPipe } from '../../shared/pipes/currency-format.pipe';
@Component({
  selector: 'app-transfer',
  standalone: true,
  imports: [FormsModule, CurrencyFormatPipe],
  templateUrl: './transfer.component.html',
  styleUrl: './transfer.component.css'
})
export class TransferComponent implements OnInit {
  currencies: Currency[] = [];
  step = 1; // 1 = transfer details, 2 = recipient details

  // Step 1
  fromCode = 'USD';
  toCode = 'EUR';
  amount: number | null = null;
  preview: FeePreviewResponse | null = null;
  previewing = false;
  previewError = '';

  // Step 2
  accountHolderName = '';
  bankName = '';
  accountNumber = '';
  swiftCode = '';
  country = '';
  routingNumber = '';

  // Result
  sending = false;
  sendError = '';
  success: Transaction | null = null;

  constructor(
    private currencyService: CurrencyService,
    private transactionService: TransactionService,
    private router: Router,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit() {
    this.currencyService.getCurrencies().subscribe({
      next: c => { this.currencies = c; this.cdr.detectChanges(); }
    });
  }

  onPreview() {
    if (!this.amount || this.amount <= 0) return;
    this.previewing = true;
    this.previewError = '';
    this.preview = null;
    this.transactionService.preview({
      fromCurrencyCode: this.fromCode,
      toCurrencyCode: this.toCode,
      amount: this.amount
    }).subscribe({
      next: r => { this.preview = r; this.previewing = false; this.cdr.detectChanges(); },
      error: () => { this.previewError = 'No rate available for this pair.'; this.previewing = false; this.cdr.detectChanges(); }
    });
  }

  goToStep2() {
    if (!this.preview) return;
    this.step = 2;
    this.cdr.detectChanges();
  }

  goBack() {
    this.step = 1;
    this.sendError = '';
    this.cdr.detectChanges();
  }

  onSend() {
    this.sending = true;
    this.sendError = '';
    this.transactionService.send({
      fromCurrencyCode: this.fromCode,
      toCurrencyCode: this.toCode,
      amount: this.amount!,
      recipient: {
        accountHolderName: this.accountHolderName,
        bankName: this.bankName,
        accountNumber: this.accountNumber,
        swiftCode: this.swiftCode,
        country: this.country,
        routingNumber: this.routingNumber
      }
    }).subscribe({
      next: t => { this.success = t; this.sending = false; this.cdr.detectChanges(); },
      error: () => { this.sendError = 'Transfer failed. Please try again.'; this.sending = false; this.cdr.detectChanges(); }
    });
  }

  viewHistory() {
    this.router.navigate(['/transactions']);
  }

  reset() {
    this.step = 1;
    this.amount = null;
    this.preview = null;
    this.success = null;
    this.accountHolderName = '';
    this.bankName = '';
    this.accountNumber = '';
    this.swiftCode = '';
    this.country = '';
    this.routingNumber = '';
    this.cdr.detectChanges();
  }
}
