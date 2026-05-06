using ForexService.Data;
using ForexService.Models;
using ForexService.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ForexService.Repositories
{
    public class CurrencyRepository(AppDbContext context) : ICurrencyRepository
    {
        public async Task<List<Currency>> GetAllActiveAsync() =>
            await context.Currencies.Where(c => c.IsActive).OrderBy(c => c.Code).ToListAsync();

        public async Task<Currency?> GetByCodeAsync(string code) =>
            await context.Currencies.FirstOrDefaultAsync(c => c.Code == code.ToUpper() && c.IsActive);

        public async Task<ExchangeRate?> GetRateAsync(int fromId, int toId, DateOnly date) =>
            await context.ExchangeRates
                .FirstOrDefaultAsync(r => r.FromCurrencyId == fromId && r.ToCurrencyId == toId && r.Date == date);

        public async Task<ExchangeRate?> GetLatestRateAsync(int fromId, int toId) =>
            await context.ExchangeRates
                .Where(r => r.FromCurrencyId == fromId && r.ToCurrencyId == toId)
                .OrderByDescending(r => r.Date)
                .FirstOrDefaultAsync();

        public async Task<List<ExchangeRate>> GetHistoricalRatesAsync(int fromId, int toId, int days) =>
            await context.ExchangeRates
                .Where(r => r.FromCurrencyId == fromId && r.ToCurrencyId == toId
                         && r.Date >= DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-days)))
                .OrderBy(r => r.Date)
                .ToListAsync();

        public async Task<List<ExchangeRate>> GetRatesByDateAsync(DateOnly date) =>
            await context.ExchangeRates
                .Include(r => r.FromCurrency)
                .Include(r => r.ToCurrency)
                .Where(r => r.Date == date)
                .ToListAsync();

        public async Task<List<ExchangeRate>> GetLatestRatesAsync() =>
            await context.ExchangeRates
                .Include(r => r.FromCurrency)
                .Include(r => r.ToCurrency)
                .Where(r => r.Date == context.ExchangeRates
                    .Where(x => x.FromCurrencyId == r.FromCurrencyId && x.ToCurrencyId == r.ToCurrencyId)
                    .Max(x => x.Date))
                .ToListAsync();

        public async Task UpsertRateAsync(ExchangeRate rate)
        {
            var existing = await GetRateAsync(rate.FromCurrencyId, rate.ToCurrencyId, rate.Date);
            if (existing is null)
                await context.ExchangeRates.AddAsync(rate);
            else
            {
                existing.Rate = rate.Rate;
                existing.CreatedByAdminId = rate.CreatedByAdminId;
                existing.CreatedAt = DateTime.UtcNow;
            }
            await context.SaveChangesAsync();
        }
    }
}
