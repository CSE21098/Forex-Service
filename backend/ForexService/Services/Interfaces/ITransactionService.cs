using ForexService.DTOs.Transaction;
using ForexService.Helpers;

namespace ForexService.Services.Interfaces
{
    public interface ITransactionService
    {
        Task<FeePreviewResponseDto> PreviewFeeAsync(FeePreviewDto dto);
        Task<TransactionResponseDto> SendMoneyAsync(SendMoneyDto dto, int senderId);
        Task<PagedResult<TransactionResponseDto>> GetHistoryAsync(int senderId, TransactionFilterDto filter);
        Task<TransactionResponseDto> GetByIdAsync(int id, int senderId);
        Task<byte[]> GeneratePdfReceiptAsync(int id, int senderId);
    }
}
