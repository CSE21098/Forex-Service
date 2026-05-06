using ForexService.Data;
using ForexService.DTOs.Admin;
using ForexService.Models;
using ForexService.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ForexService.Repositories
{
    public class AdminRepository(AppDbContext context) : IAdminRepository
    {
        private IQueryable<Transaction> Completed =>
            context.Transactions.Where(t => t.Status == TransactionStatus.Completed);

        public async Task<EarningsSummaryDto> GetSummaryAsync(DateTime? from, DateTime? to)
        {
            var query = Completed;
            if (from.HasValue) query = query.Where(t => t.CreatedAt >= from.Value);
            if (to.HasValue)   query = query.Where(t => t.CreatedAt <= to.Value);

            return await query.GroupBy(_ => 1).Select(g => new EarningsSummaryDto
            {
                TotalEarnings     = g.Sum(t => t.Fee),
                TotalTransactions = g.Count(),
                TotalVolume       = g.Sum(t => t.Amount),
                AverageFee        = g.Average(t => t.Fee)
            }).FirstOrDefaultAsync() ?? new EarningsSummaryDto();
        }

        public async Task<List<EarningsByDayDto>> GetEarningsByDayAsync(int days)
        {
            var since = DateTime.UtcNow.AddDays(-days);
            return await Completed
                .Where(t => t.CreatedAt >= since)
                .GroupBy(t => DateOnly.FromDateTime(t.CreatedAt))
                .Select(g => new EarningsByDayDto
                {
                    Date             = g.Key,
                    TotalFees        = g.Sum(t => t.Fee),
                    TransactionCount = g.Count()
                })
                .OrderBy(x => x.Date)
                .ToListAsync();
        }

        public async Task<List<EarningsByMonthDto>> GetEarningsByMonthAsync(int months)
        {
            var since = DateTime.UtcNow.AddMonths(-months);
            return await Completed
                .Where(t => t.CreatedAt >= since)
                .GroupBy(t => new { t.CreatedAt.Year, t.CreatedAt.Month })
                .Select(g => new EarningsByMonthDto
                {
                    Year             = g.Key.Year,
                    Month            = g.Key.Month,
                    TotalFees        = g.Sum(t => t.Fee),
                    TransactionCount = g.Count()
                })
                .OrderBy(x => x.Year).ThenBy(x => x.Month)
                .ToListAsync();
        }

        public async Task<List<EarningsByYearDto>> GetEarningsByYearAsync() =>
            await Completed
                .GroupBy(t => t.CreatedAt.Year)
                .Select(g => new EarningsByYearDto
                {
                    Year             = g.Key,
                    TotalFees        = g.Sum(t => t.Fee),
                    TransactionCount = g.Count()
                })
                .OrderBy(x => x.Year)
                .ToListAsync();

        public async Task<List<TopCurrencyPairDto>> GetTopCurrencyPairsAsync(int top) =>
            await Completed
                .Include(t => t.FromCurrency)
                .Include(t => t.ToCurrency)
                .GroupBy(t => new { t.FromCurrencyId, t.ToCurrencyId })
                .Select(g => new TopCurrencyPairDto
                {
                    FromCurrency     = g.First().FromCurrency.Code,
                    ToCurrency       = g.First().ToCurrency.Code,
                    TransactionCount = g.Count(),
                    TotalVolume      = g.Sum(t => t.Amount)
                })
                .OrderByDescending(x => x.TransactionCount)
                .Take(top)
                .ToListAsync();

        public async Task<List<TopUserDto>> GetTopUsersAsync(int top) =>
            await Completed
                .Include(t => t.Sender)
                .GroupBy(t => t.SenderId)
                .Select(g => new TopUserDto
                {
                    UserId           = g.Key,
                    FullName         = g.First().Sender.FullName,
                    Email            = g.First().Sender.Email,
                    TransactionCount = g.Count(),
                    TotalVolume      = g.Sum(t => t.Amount),
                    TotalFeesPaid    = g.Sum(t => t.Fee)
                })
                .OrderByDescending(x => x.TotalVolume)
                .Take(top)
                .ToListAsync();
    }
}
