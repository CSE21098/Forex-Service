namespace ForexService.DTOs.Admin
{
    public class EarningsByDayDto
    {
        public DateOnly Date { get; set; }
        public decimal TotalFees { get; set; }
        public int TransactionCount { get; set; }
    }

    public class EarningsByMonthDto
    {
        public int Year { get; set; }
        public int Month { get; set; }
        public decimal TotalFees { get; set; }
        public int TransactionCount { get; set; }
    }

    public class EarningsByYearDto
    {
        public int Year { get; set; }
        public decimal TotalFees { get; set; }
        public int TransactionCount { get; set; }
    }

    public class TopCurrencyPairDto
    {
        public string FromCurrency { get; set; } = string.Empty;
        public string ToCurrency { get; set; } = string.Empty;
        public int TransactionCount { get; set; }
        public decimal TotalVolume { get; set; }
    }

    public class TopUserDto
    {
        public int UserId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public int TransactionCount { get; set; }
        public decimal TotalVolume { get; set; }
        public decimal TotalFeesPaid { get; set; }
    }

    public class EarningsSummaryDto
    {
        public decimal TotalEarnings { get; set; }
        public int TotalTransactions { get; set; }
        public decimal TotalVolume { get; set; }
        public decimal AverageFee { get; set; }
    }

    public class AdminDashboardDto
    {
        public EarningsSummaryDto Summary { get; set; } = null!;
        public List<EarningsByDayDto> Last30Days { get; set; } = [];
        public List<TopCurrencyPairDto> TopPairs { get; set; } = [];
        public List<TopUserDto> TopUsers { get; set; } = [];
    }
}
