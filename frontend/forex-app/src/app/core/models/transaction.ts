export interface RecipientDetails {
  accountHolderName: string;
  bankName: string;
  accountNumber: string;
  swiftCode: string;
  country: string;
  routingNumber?: string;
}

export interface SendMoneyDto {
  fromCurrencyCode: string;
  toCurrencyCode: string;
  amount: number;
  recipient: RecipientDetails;
}

export interface FeePreviewRequest {
  fromCurrencyCode: string;
  toCurrencyCode: string;
  amount: number;
}

export interface FeePreviewResponse {
  amount: number;
  fee: number;
  amountAfterFee: number;
  rate: number;
  convertedAmount: number;
  fromCurrency: string;
  toCurrency: string;
}

export interface Transaction {
  id: number;
  fromCurrency: string;
  toCurrency: string;
  amount: number;
  fee: number;
  convertedAmount: number;
  rateApplied: number;
  status: string;
  reference: string;
  createdAt: string;
  recipient: {
    accountHolderName: string;
    bankName: string;
    accountNumber: string;
    swiftCode: string;
    country: string;
  };
}

export interface TransactionFilter {
  status?: string;
  fromCurrency?: string;
  toCurrency?: string;
  from?: string;
  to?: string;
  search?: string;
  sortBy?: string;
  sortDir?: string;
  page?: number;
  pageSize?: number;
}

export interface PagedResult<T> {
  data: T[];
  totalCount: number;
  page: number;
  pageSize: number;
  totalPages: number;
}
