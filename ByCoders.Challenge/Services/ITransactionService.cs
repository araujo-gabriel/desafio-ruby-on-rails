using ByCoders.Challenge.Models;

namespace ByCoders.Challenge.Services;

public interface ITransactionService
{
    Task<int> ImportCnabFileAsync(Stream fileStream);
    Task<IEnumerable<StoreBalance>> GetStoreBalancesSummaryAsync();
    Task<IEnumerable<Transaction>> GetTransactionsByStoreIdAsync(int storeId);
}

