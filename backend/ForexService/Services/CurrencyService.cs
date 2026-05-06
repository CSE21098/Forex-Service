using ForexService.DTOs.Currency;
using ForexService.Models;
using ForexService.Repositories.Interfaces;
using ForexService.Services.Interfaces;

namespace ForexService.Services
{
    public class CurrencyService(
        ICurrencyRepository currencyRepository,
        ILogger<CurrencyService> logger) : ICurrencyService
    {
        public async Task<List<CurrencyDto>> GetAllCurrenciesAsync()
        {
            var currencies = await currencyRepository.GetAllActiveAsync();
            return currencies.Select(c => new CurrencyDto
            {
                Id = c.Id,
                Code = c.Code,
                Name = c.Name,
                Symbol = c.Symbol,
                FlagEmoji = c.FlagEmoji,
                IsActive = c.IsActive
            }).ToList();
        }

        public async Task<List<ExchangeRateDto>> GetLatestRatesAsync()
        {
            var rates = await currencyRepository.GetLatestRatesAsync();
            return rates.Select(MapToDto).ToList();
        }

        public async Task<List<ExchangeRateDto>> GetRatesByDateAsync(DateOnly date)
        {
            var rates = await currencyRepository.GetRatesByDateAsync(date);
            return rates.Select(MapToDto).ToList();
        }

        public async Task<ExchangeRateDto> UpsertRateAsync(UpsertRateDto dto, int adminId)
        {
            var from = await currencyRepository.GetByCodeAsync(dto.FromCurrencyCode)
                ?? throw new KeyNotFoundException($"Currency not found: {dto.FromCurrencyCode}");
            var to = await currencyRepository.GetByCodeAsync(dto.ToCurrencyCode)
                ?? throw new KeyNotFoundException($"Currency not found: {dto.ToCurrencyCode}");

            var rate = new ExchangeRate
            {
                FromCurrencyId = from.Id,
                ToCurrencyId = to.Id,
                Rate = dto.Rate,
                Date = dto.Date,
                CreatedByAdminId = adminId
            };

            await currencyRepository.UpsertRateAsync(rate);
            logger.LogInformation("Rate upserted: {From}->{To} = {Rate} on {Date}", from.Code, to.Code, dto.Rate, dto.Date);

            return new ExchangeRateDto
            {
                FromCurrency = from.Code,
                ToCurrency = to.Code,
                Rate = dto.Rate,
                Date = dto.Date
            };
        }

        public async Task<ConvertResponseDto> ConvertAsync(ConvertRequestDto dto)
        {
            var from = await currencyRepository.GetByCodeAsync(dto.FromCurrencyCode)
                ?? throw new KeyNotFoundException($"Currency not found: {dto.FromCurrencyCode}");
            var to = await currencyRepository.GetByCodeAsync(dto.ToCurrencyCode)
                ?? throw new KeyNotFoundException($"Currency not found: {dto.ToCurrencyCode}");

            var rate = await currencyRepository.GetLatestRateAsync(from.Id, to.Id)
                ?? throw new InvalidOperationException($"No exchange rate available for {dto.FromCurrencyCode} → {dto.ToCurrencyCode}.");

            return new ConvertResponseDto
            {
                FromCurrency = from.Code,
                ToCurrency = to.Code,
                Amount = dto.Amount,
                ConvertedAmount = Math.Round(dto.Amount * rate.Rate, 2),
                Rate = rate.Rate,
                RateDate = rate.Date
            };
        }

        public async Task<List<HistoricalRateDto>> GetHistoricalRatesAsync(string fromCode, string toCode, int days)
        {
            var from = await currencyRepository.GetByCodeAsync(fromCode)
                ?? throw new KeyNotFoundException($"Currency not found: {fromCode}");
            var to = await currencyRepository.GetByCodeAsync(toCode)
                ?? throw new KeyNotFoundException($"Currency not found: {toCode}");

            var rates = await currencyRepository.GetHistoricalRatesAsync(from.Id, to.Id, days);
            return rates.Select(r => new HistoricalRateDto { Date = r.Date, Rate = r.Rate }).ToList();
        }

        private static ExchangeRateDto MapToDto(ExchangeRate r) => new()
        {
            Id = r.Id,
            FromCurrency = r.FromCurrency.Code,
            ToCurrency = r.ToCurrency.Code,
            Rate = r.Rate,
            Date = r.Date
        };
    }
}
