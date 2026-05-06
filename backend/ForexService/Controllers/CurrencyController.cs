using System.Security.Claims;
using ForexService.DTOs.Currency;
using ForexService.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ForexService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CurrencyController(ICurrencyService currencyService) : ControllerBase
    {
        // GET api/currency
        [HttpGet]
        public async Task<ActionResult<List<CurrencyDto>>> GetAll() =>
            Ok(await currencyService.GetAllCurrenciesAsync());

        // GET api/currency/rates/latest
        [HttpGet("rates/latest")]
        public async Task<ActionResult<List<ExchangeRateDto>>> GetLatestRates() =>
            Ok(await currencyService.GetLatestRatesAsync());

        // GET api/currency/rates?date=2025-04-30
        [HttpGet("rates")]
        public async Task<ActionResult<List<ExchangeRateDto>>> GetRatesByDate([FromQuery] DateOnly date) =>
            Ok(await currencyService.GetRatesByDateAsync(date));

        // POST api/currency/rates  [Admin only]
        [HttpPost("rates")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ExchangeRateDto>> UpsertRate([FromBody] UpsertRateDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var adminId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var result = await currencyService.UpsertRateAsync(dto, adminId);
            return Ok(result);
        }

        // POST api/currency/convert
        [HttpPost("convert")]
        [Authorize]
        public async Task<ActionResult<ConvertResponseDto>> Convert([FromBody] ConvertRequestDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            return Ok(await currencyService.ConvertAsync(dto));
        }

        // GET api/currency/historical?from=USD&to=EUR&days=30
        [HttpGet("historical")]
        [Authorize]
        public async Task<ActionResult<List<HistoricalRateDto>>> GetHistorical(
            [FromQuery] string from,
            [FromQuery] string to,
            [FromQuery] int days = 30) =>
            Ok(await currencyService.GetHistoricalRatesAsync(from, to, days));
    }
}
