using ForexService.DTOs.Admin;
using ForexService.Repositories.Interfaces;
using ForexService.Services.Interfaces;

namespace ForexService.Services
{
    public class ReportService(IAdminRepository adminRepository) : IReportService
    {
        public async Task<AdminDashboardDto> GetDashboardAsync() => new()
        {
            Summary    = await adminRepository.GetSummaryAsync(null, null),
            Last30Days = await adminRepository.GetEarningsByDayAsync(30),
            TopPairs   = await adminRepository.GetTopCurrencyPairsAsync(5),
            TopUsers   = await adminRepository.GetTopUsersAsync(5)
        };

        public Task<EarningsSummaryDto> GetSummaryAsync(DateTime? from, DateTime? to) =>
            adminRepository.GetSummaryAsync(from, to);

        public Task<List<EarningsByDayDto>> GetEarningsByDayAsync(int days) =>
            adminRepository.GetEarningsByDayAsync(days);

        public Task<List<EarningsByMonthDto>> GetEarningsByMonthAsync(int months) =>
            adminRepository.GetEarningsByMonthAsync(months);

        public Task<List<EarningsByYearDto>> GetEarningsByYearAsync() =>
            adminRepository.GetEarningsByYearAsync();

        public Task<List<TopCurrencyPairDto>> GetTopCurrencyPairsAsync(int top) =>
            adminRepository.GetTopCurrencyPairsAsync(top);

        public Task<List<TopUserDto>> GetTopUsersAsync(int top) =>
            adminRepository.GetTopUsersAsync(top);
    }
}
