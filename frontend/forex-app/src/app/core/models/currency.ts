export interface Currency {
  id: number;
  code: string;
  name: string;
  symbol: string;
  flagEmoji: string;
  isActive: boolean;
}

export interface ExchangeRate {
  id: number;
  fromCurrency: string;
  toCurrency: string;
  rate: number;
  date: string;
}

export interface ConvertRequest {
  fromCurrencyCode: string;
  toCurrencyCode: string;
  amount: number;
}

export interface ConvertResponse {
  fromCurrency: string;
  toCurrency: string;
  amount: number;
  convertedAmount: number;
  rate: number;
  rateDate: string;
}

export interface HistoricalRate {
  date: string;
  rate: number;
}

export interface UpsertRateDto {
  fromCurrencyCode: string;
  toCurrencyCode: string;
  rate: number;
  date: string;
}
