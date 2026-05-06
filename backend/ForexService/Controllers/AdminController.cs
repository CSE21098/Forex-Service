using System.Security.Claims;
using ForexService.DTOs.Admin;
using ForexService.DTOs.Currency;
using ForexService.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ForexService.Controllers
{
    [Route("api/admin")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class AdminController(
        ICurrencyService currencyService,
        IReportService reportService) : ControllerBase
    {
        private int AdminId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        // ── Rate Manager ─────────────────────────────────────────────────────

        // GET api/admin/rates?date=2025-04-30
        [HttpGet("rates")]
        public async Task<ActionResult<List<ExchangeRateDto>>> GetRates([FromQuery] DateOnly date) =>
            Ok(await currencyService.GetRatesByDateAsync(date));

        // POST api/admin/rates
        [HttpPost("rates")]
        public async Task<ActionResult<ExchangeRateDto>> UpsertRate([FromBody] UpsertRateDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            return Ok(await currencyService.UpsertRateAsync(dto, AdminId));
        }

        // ── Reports & Analytics ───────────────────────────────────────────────

        // GET api/admin/dashboard
        [HttpGet("dashboard")]
        public async Task<ActionResult<AdminDashboardDto>> GetDashboard() =>
            Ok(await reportService.GetDashboardAsync());

        // GET api/admin/reports/summary?from=2025-01-01&to=2025-04-30
        [HttpGet("reports/summary")]
        public async Task<ActionResult<EarningsSummaryDto>> GetSummary(
            [FromQuery] DateTime? from, [FromQuery] DateTime? to) =>
            Ok(await reportService.GetSummaryAsync(from, to));
        // GET api/admin/reports/earnings/daily?days=30
        [HttpGet("reports/earnings/daily")]
        public async Task<ActionResult<List<EarningsByDayDto>>> GetDailyEarnings(
            [FromQuery] int days = 30) =>
            Ok(await reportService.GetEarningsByDayAsync(days));

        // GET api/admin/reports/earnings/monthly?months=12
        [HttpGet("reports/earnings/monthly")]
        public async Task<ActionResult<List<EarningsByMonthDto>>> GetMonthlyEarnings(
            [FromQuery] int months = 12) =>
            Ok(await reportService.GetEarningsByMonthAsync(months));

        // GET api/admin/reports/earnings/yearly
        [HttpGet("reports/earnings/yearly")]
        public async Task<ActionResult<List<EarningsByYearDto>>> GetYearlyEarnings() =>
            Ok(await reportService.GetEarningsByYearAsync());

        // GET api/admin/reports/top-pairs?top=5
        [HttpGet("reports/top-pairs")]
        public async Task<ActionResult<List<TopCurrencyPairDto>>> GetTopPairs(
            [FromQuery] int top = 5) =>
            Ok(await reportService.GetTopCurrencyPairsAsync(top));

        // GET api/admin/reports/top-users?top=10
        [HttpGet("reports/top-users")]
        public async Task<ActionResult<List<TopUserDto>>> GetTopUsers(
            [FromQuery] int top = 10) =>
            Ok(await reportService.GetTopUsersAsync(top));
    }
}
