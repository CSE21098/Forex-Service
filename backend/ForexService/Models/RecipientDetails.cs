using System.ComponentModel.DataAnnotations;

namespace ForexService.Models
{
    public class RecipientDetails
    {
        public int Id { get; set; }

        [Required, MaxLength(150)]
        public string AccountHolderName { get; set; } = string.Empty;

        [Required, MaxLength(200)]
        public string BankName { get; set; } = string.Empty;

        // Stored encrypted
        [Required]
        public string AccountNumberEncrypted { get; set; } = string.Empty;

        [MaxLength(20)]
        public string SwiftCode { get; set; } = string.Empty;

        [MaxLength(100)]
        public string Country { get; set; } = string.Empty;

        [MaxLength(50)]
        public string RoutingNumber { get; set; } = string.Empty;

        public Transaction Transaction { get; set; } = null!;
    }
}
