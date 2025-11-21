using ByCoders.Challenge.Models;

namespace ByCoders.Challenge.Repositories;

public interface ITransactionTypeRepository
{
    Task<TransactionType?> GetByCodeAsync(int code);
}

