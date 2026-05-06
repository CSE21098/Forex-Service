using System.ComponentModel.DataAnnotations;

namespace ForexService.DTOs.Transaction
{
    public class RecipientDetailsDto
    {
        [Required, MaxLength(150)]
        public string AccountHolderName { get; set; } = string.Empty;

        [Required, MaxLength(200)]
        public string BankName { get; set; } = string.Empty;

        [Required]
        public string AccountNumber { get; set; } = string.Empty;

        [MaxLength(20)]
        public string SwiftCode { get; set; } = string.Empty;

        [MaxLength(100)]
        public string Country { get; set; } = string.Empty;

        [MaxLength(50)]
        public string RoutingNumber { get; set; } = string.Empty;
    }

    public class SendMoneyDto
    {
        [Required]
        public string FromCurrencyCode { get; set; } = string.Empty;

        [Required]
        public string ToCurrencyCode { get; set; } = string.Empty;

        [Required, Range(0.01, double.MaxValue)]
        public decimal Amount { get; set; }

        [Required]
        public RecipientDetailsDto Recipient { get; set; } = null!;
    }

    public class FeePreviewDto
    {
        [Required]
        public string FromCurrencyCode { get; set; } = string.Empty;

        [Required]
        public string ToCurrencyCode { get; set; } = string.Empty;

        [Required, Range(0.01, double.MaxValue)]
        public decimal Amount { get; set; }
    }

    public class FeePreviewResponseDto
    {
        public decimal Amount { get; set; }
        public decimal Fee { get; set; }
        public decimal AmountAfterFee { get; set; }
        public decimal Rate { get; set; }
        public decimal ConvertedAmount { get; set; }
        public string FromCurrency { get; set; } = string.Empty;
        public string ToCurrency { get; set; } = string.Empty;
    }

    public class TransactionResponseDto
    {
        public int Id { get; set; }
        public string FromCurrency { get; set; } = string.Empty;
        public string ToCurrency { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public decimal Fee { get; set; }
        public decimal ConvertedAmount { get; set; }
        public decimal RateApplied { get; set; }
        public string Status { get; set; } = string.Empty;
        public string Reference { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public RecipientSummaryDto Recipient { get; set; } = null!;
    }

    public class RecipientSummaryDto
    {
        public string AccountHolderName { get; set; } = string.Empty;
        public string BankName { get; set; } = string.Empty;
        public string AccountNumber { get; set; } = string.Empty;
        public string SwiftCode { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
    }

    public class TransactionFilterDto
    {
        public string? Status { get; set; }
        public string? FromCurrency { get; set; }
        public string? ToCurrency { get; set; }
        public DateTime? From { get; set; }
        public DateTime? To { get; set; }
        public string? Search { get; set; }
        public string SortBy { get; set; } = "createdAt";
        public string SortDir { get; set; } = "desc";
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}
