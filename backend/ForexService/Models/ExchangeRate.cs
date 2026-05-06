using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ForexService.Models
{
    public class ExchangeRate
    {
        public int Id { get; set; }

        public int FromCurrencyId { get; set; }
        public int ToCurrencyId { get; set; }

        [Column(TypeName = "decimal(18,6)")]
        public decimal Rate { get; set; }

        public DateOnly Date { get; set; }

        public int? CreatedByAdminId { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [ForeignKey(nameof(FromCurrencyId))]
        public Currency FromCurrency { get; set; } = null!;

        [ForeignKey(nameof(ToCurrencyId))]
        public Currency ToCurrency { get; set; } = null!;

        [ForeignKey(nameof(CreatedByAdminId))]
        public User? CreatedByAdmin { get; set; }
    }
}
