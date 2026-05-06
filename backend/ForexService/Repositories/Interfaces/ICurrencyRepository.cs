using ForexService.Models;

namespace ForexService.Repositories.Interfaces
{
    public interface ICurrencyRepository
    {
        Task<List<Currency>> GetAllActiveAsync();
        Task<Currency?> GetByCodeAsync(string code);
        Task<ExchangeRate?> GetRateAsync(int fromId, int toId, DateOnly date);
        Task<ExchangeRate?> GetLatestRateAsync(int fromId, int toId);
        Task<List<ExchangeRate>> GetHistoricalRatesAsync(int fromId, int toId, int days);
        Task<List<ExchangeRate>> GetRatesByDateAsync(DateOnly date);
        Task<List<ExchangeRate>> GetLatestRatesAsync();
        Task UpsertRateAsync(ExchangeRate rate);
    }
}
