using ForexService.Data;
using ForexService.DTOs.Transaction;
using ForexService.Helpers;
using ForexService.Models;
using ForexService.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ForexService.Repositories
{
    public class TransactionRepository(AppDbContext context) : ITransactionRepository
    {
        public async Task<Transaction?> GetByIdAsync(int id, int senderId) =>
            await context.Transactions
                .Include(t => t.FromCurrency)
                .Include(t => t.ToCurrency)
                .Include(t => t.RecipientDetails)
                .FirstOrDefaultAsync(t => t.Id == id && t.SenderId == senderId);

        public async Task<PagedResult<Transaction>> GetByUserAsync(int senderId, TransactionFilterDto filter)
        {
            var query = context.Transactions
                .Include(t => t.FromCurrency)
                .Include(t => t.ToCurrency)
                .Include(t => t.RecipientDetails)
                .Where(t => t.SenderId == senderId)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(filter.Status) &&
                Enum.TryParse<TransactionStatus>(filter.Status, true, out var status))
                query = query.Where(t => t.Status == status);

            if (!string.IsNullOrWhiteSpace(filter.FromCurrency))
                query = query.Where(t => t.FromCurrency.Code == filter.FromCurrency.ToUpper());

            if (!string.IsNullOrWhiteSpace(filter.ToCurrency))
                query = query.Where(t => t.ToCurrency.Code == filter.ToCurrency.ToUpper());

            if (filter.From.HasValue)
                query = query.Where(t => t.CreatedAt >= filter.From.Value);

            if (filter.To.HasValue)
                query = query.Where(t => t.CreatedAt <= filter.To.Value);

            if (!string.IsNullOrWhiteSpace(filter.Search))
                query = query.Where(t => t.RecipientDetails.AccountHolderName.Contains(filter.Search)
                                      || t.RecipientDetails.BankName.Contains(filter.Search));

            query = filter.SortBy.ToLower() switch
            {
                "amount"    => filter.SortDir == "asc" ? query.OrderBy(t => t.Amount)    : query.OrderByDescending(t => t.Amount),
                "converted" => filter.SortDir == "asc" ? query.OrderBy(t => t.ConvertedAmount) : query.OrderByDescending(t => t.ConvertedAmount),
                _           => filter.SortDir == "asc" ? query.OrderBy(t => t.CreatedAt) : query.OrderByDescending(t => t.CreatedAt)
            };

            return await PaginationHelper.PaginateAsync(query, filter.Page, filter.PageSize);
        }

        public async Task<Transaction> CreateAsync(Transaction transaction)
        {
            await context.Transactions.AddAsync(transaction);
            await context.SaveChangesAsync();
            return transaction;
        }
    }
}
