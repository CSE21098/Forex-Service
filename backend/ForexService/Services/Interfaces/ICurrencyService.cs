using ForexService.DTOs.Currency;

namespace ForexService.Services.Interfaces
{
    public interface ICurrencyService
    {
        Task<List<CurrencyDto>> GetAllCurrenciesAsync();
        Task<List<ExchangeRateDto>> GetLatestRatesAsync();
        Task<List<ExchangeRateDto>> GetRatesByDateAsync(DateOnly date);
        Task<ExchangeRateDto> UpsertRateAsync(UpsertRateDto dto, int adminId);
        Task<ConvertResponseDto> ConvertAsync(ConvertRequestDto dto);
        Task<List<HistoricalRateDto>> GetHistoricalRatesAsync(string fromCode, string toCode, int days);
    }
}
