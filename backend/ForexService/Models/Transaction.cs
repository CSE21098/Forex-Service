using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ForexService.Models
{
    public enum TransactionStatus { Pending, Completed, Failed, Cancelled }

    public class Transaction
    {
        public int Id { get; set; }

        public int SenderId { get; set; }
        public int FromCurrencyId { get; set; }
        public int ToCurrencyId { get; set; }

        [Column(TypeName = "decimal(18,4)")]
        public decimal Amount { get; set; }

        [Column(TypeName = "decimal(18,4)")]
        public decimal ConvertedAmount { get; set; }

        [Column(TypeName = "decimal(18,4)")]
        public decimal Fee { get; set; }

        [Column(TypeName = "decimal(18,6)")]
        public decimal RateApplied { get; set; }

        public TransactionStatus Status { get; set; } = TransactionStatus.Pending;

        // Encrypted transaction reference
        [Required]
        public string ReferenceEncrypted { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [ForeignKey(nameof(SenderId))]
        public User Sender { get; set; } = null!;

        [ForeignKey(nameof(FromCurrencyId))]
        public Currency FromCurrency { get; set; } = null!;

        [ForeignKey(nameof(ToCurrencyId))]
        public Currency ToCurrency { get; set; } = null!;

        public RecipientDetails RecipientDetails { get; set; } = null!;
    }
}
