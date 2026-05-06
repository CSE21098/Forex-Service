using ForexService.DTOs.Admin;

namespace ForexService.Repositories.Interfaces
{
    public interface IAdminRepository
    {
        Task<EarningsSummaryDto> GetSummaryAsync(DateTime? from, DateTime? to);
        Task<List<EarningsByDayDto>> GetEarningsByDayAsync(int days);
        Task<List<EarningsByMonthDto>> GetEarningsByMonthAsync(int months);
        Task<List<EarningsByYearDto>> GetEarningsByYearAsync();
        Task<List<TopCurrencyPairDto>> GetTopCurrencyPairsAsync(int top);
        Task<List<TopUserDto>> GetTopUsersAsync(int top);
    }
}
