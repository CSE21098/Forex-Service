using ForexService.DTOs.Transaction;
using ForexService.Helpers;
using ForexService.Models;
using ForexService.Repositories.Interfaces;
using ForexService.Services.Interfaces;

namespace ForexService.Services
{
    public class TransactionService(
        ITransactionRepository transactionRepository,
        ICurrencyRepository currencyRepository,
        IConfiguration config,
        ILogger<TransactionService> logger) : ITransactionService
    {
        private decimal FeePercent => decimal.Parse(config["TransactionFeePercent"] ?? "1.5");
        private string EncKey => config["Encryption:Key"]!;

        public async Task<FeePreviewResponseDto> PreviewFeeAsync(FeePreviewDto dto)
        {
            var from = await currencyRepository.GetByCodeAsync(dto.FromCurrencyCode)
                ?? throw new KeyNotFoundException($"Currency not found: {dto.FromCurrencyCode}");
            var to = await currencyRepository.GetByCodeAsync(dto.ToCurrencyCode)
                ?? throw new KeyNotFoundException($"Currency not found: {dto.ToCurrencyCode}");

            var rate = await currencyRepository.GetLatestRateAsync(from.Id, to.Id)
                ?? throw new InvalidOperationException($"No rate available for {dto.FromCurrencyCode} → {dto.ToCurrencyCode}.");

            var fee = Math.Round(dto.Amount * FeePercent / 100, 2);
            var amountAfterFee = dto.Amount - fee;
            var converted = Math.Round(amountAfterFee * rate.Rate, 2);

            return new FeePreviewResponseDto
            {
                Amount = dto.Amount,
                Fee = fee,
                AmountAfterFee = amountAfterFee,
                Rate = rate.Rate,
                ConvertedAmount = converted,
                FromCurrency = from.Code,
                ToCurrency = to.Code
            };
        }

        public async Task<TransactionResponseDto> SendMoneyAsync(SendMoneyDto dto, int senderId)
        {
            var from = await currencyRepository.GetByCodeAsync(dto.FromCurrencyCode)
                ?? throw new KeyNotFoundException($"Currency not found: {dto.FromCurrencyCode}");
            var to = await currencyRepository.GetByCodeAsync(dto.ToCurrencyCode)
                ?? throw new KeyNotFoundException($"Currency not found: {dto.ToCurrencyCode}");

            var rate = await currencyRepository.GetLatestRateAsync(from.Id, to.Id)
                ?? throw new InvalidOperationException($"No rate available for {dto.FromCurrencyCode} → {dto.ToCurrencyCode}.");

            var fee = Math.Round(dto.Amount * FeePercent / 100, 2);
            var converted = Math.Round((dto.Amount - fee) * rate.Rate, 2);
            var reference = $"FX-{DateTime.UtcNow:yyyyMMddHHmmss}-{Guid.NewGuid():N}"[..28];

            var transaction = new Transaction
            {
                SenderId = senderId,
                FromCurrencyId = from.Id,
                ToCurrencyId = to.Id,
                Amount = dto.Amount,
                Fee = fee,
                ConvertedAmount = converted,
                RateApplied = rate.Rate,
                Status = TransactionStatus.Completed,
                ReferenceEncrypted = EncryptionHelper.Encrypt(reference, EncKey),
                RecipientDetails = new RecipientDetails
                {
                    AccountHolderName = dto.Recipient.AccountHolderName,
                    BankName = dto.Recipient.BankName,
                    AccountNumberEncrypted = EncryptionHelper.Encrypt(dto.Recipient.AccountNumber, EncKey),
                    SwiftCode = dto.Recipient.SwiftCode,
                    Country = dto.Recipient.Country,
                    RoutingNumber = dto.Recipient.RoutingNumber
                }
            };

            var created = await transactionRepository.CreateAsync(transaction);
            logger.LogInformation("Transaction {Ref} created for user {UserId}", reference, senderId);

            return MapToDto(created, reference, dto.Recipient.AccountNumber);
        }

        public async Task<PagedResult<TransactionResponseDto>> GetHistoryAsync(int senderId, TransactionFilterDto filter)
        {
            var paged = await transactionRepository.GetByUserAsync(senderId, filter);
            return new PagedResult<TransactionResponseDto>
            {
                Data = paged.Data.Select(t => MapToDto(t,
                    EncryptionHelper.Decrypt(t.ReferenceEncrypted, EncKey),
                    EncryptionHelper.Decrypt(t.RecipientDetails.AccountNumberEncrypted, EncKey))),
                TotalCount = paged.TotalCount,
                Page = paged.Page,
                PageSize = paged.PageSize
            };
        }

        public async Task<TransactionResponseDto> GetByIdAsync(int id, int senderId)
        {
            var t = await transactionRepository.GetByIdAsync(id, senderId)
                ?? throw new KeyNotFoundException("Transaction not found.");
            return MapToDto(t,
                EncryptionHelper.Decrypt(t.ReferenceEncrypted, EncKey),
                EncryptionHelper.Decrypt(t.RecipientDetails.AccountNumberEncrypted, EncKey));
        }

        public async Task<byte[]> GeneratePdfReceiptAsync(int id, int senderId)
        {
            var t = await transactionRepository.GetByIdAsync(id, senderId)
                ?? throw new KeyNotFoundException("Transaction not found.");
            var reference = EncryptionHelper.Decrypt(t.ReferenceEncrypted, EncKey);
            var accountNumber = EncryptionHelper.Decrypt(t.RecipientDetails.AccountNumberEncrypted, EncKey);
            return PdfService.GenerateReceipt(t, reference, accountNumber);
        }

        private static TransactionResponseDto MapToDto(Transaction t, string reference, string accountNumber) => new()
        {
            Id = t.Id,
            FromCurrency = t.FromCurrency.Code,
            ToCurrency = t.ToCurrency.Code,
            Amount = t.Amount,
            Fee = t.Fee,
            ConvertedAmount = t.ConvertedAmount,
            RateApplied = t.RateApplied,
            Status = t.Status.ToString(),
            Reference = reference,
            CreatedAt = t.CreatedAt,
            Recipient = new RecipientSummaryDto
            {
                AccountHolderName = t.RecipientDetails.AccountHolderName,
                BankName = t.RecipientDetails.BankName,
                AccountNumber = accountNumber,
                SwiftCode = t.RecipientDetails.SwiftCode,
                Country = t.RecipientDetails.Country
            }
        };
    }
}
