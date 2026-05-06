using ForexService.Helpers;
using ForexService.Models;

namespace ForexService.Repositories.Interfaces
{
    public interface ITransactionRepository
    {
        Task<Transaction?> GetByIdAsync(int id, int senderId);
        Task<PagedResult<Transaction>> GetByUserAsync(int senderId, DTOs.Transaction.TransactionFilterDto filter);
        Task<Transaction> CreateAsync(Transaction transaction);
    }
}
