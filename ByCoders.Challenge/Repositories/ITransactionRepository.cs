using ByCoders.Challenge.Models;

namespace ByCoders.Challenge.Repositories;

public interface ITransactionRepository
{
    Task<int> InsertAsync(Transaction transaction);
    Task<IEnumerable<StoreBalance>> GetStoreBalancesSummaryAsync();
    Task<IEnumerable<Transaction>> GetByStoreIdAsync(int storeId);
}

