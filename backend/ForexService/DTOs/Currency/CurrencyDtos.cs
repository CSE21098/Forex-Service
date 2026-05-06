using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ForexService.DTOs.Currency
{
    public class CurrencyDto
    {
        public int Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Symbol { get; set; } = string.Empty;
        public string FlagEmoji { get; set; } = string.Empty;
        public bool IsActive { get; set; }
    }

    public class ExchangeRateDto
    {
        public int Id { get; set; }
        public string FromCurrency { get; set; } = string.Empty;
        public string ToCurrency { get; set; } = string.Empty;
        public decimal Rate { get; set; }
        public DateOnly Date { get; set; }
    }

    public class UpsertRateDto
    {
        [Required]
        public string FromCurrencyCode { get; set; } = string.Empty;

        [Required]
        public string ToCurrencyCode { get; set; } = string.Empty;

        [Required, Range(0.000001, double.MaxValue)]
        public decimal Rate { get; set; }

        [Required]
        public DateOnly Date { get; set; }
    }

    public class ConvertRequestDto
    {
        [Required]
        public string FromCurrencyCode { get; set; } = string.Empty;

        [Required]
        public string ToCurrencyCode { get; set; } = string.Empty;

        [Required, Range(0.01, double.MaxValue)]
        public decimal Amount { get; set; }
    }

    public class ConvertResponseDto
    {
        public string FromCurrency { get; set; } = string.Empty;
        public string ToCurrency { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public decimal ConvertedAmount { get; set; }
        public decimal Rate { get; set; }
        public DateOnly RateDate { get; set; }
    }

    public class HistoricalRateDto
    {
        public DateOnly Date { get; set; }
        public decimal Rate { get; set; }
    }
}
