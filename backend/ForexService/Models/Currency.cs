using System.ComponentModel.DataAnnotations;

namespace ForexService.Models
{
    public class Currency
    {
        public int Id { get; set; }

        [Required, MaxLength(10)]
        public string Code { get; set; } = string.Empty; // USD, EUR, GBP...

        [Required, MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(10)]
        public string Symbol { get; set; } = string.Empty;

        [MaxLength(10)]
        public string FlagEmoji { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;

        public ICollection<ExchangeRate> RatesFrom { get; set; } = [];
        public ICollection<ExchangeRate> RatesTo { get; set; } = [];
    }
}
