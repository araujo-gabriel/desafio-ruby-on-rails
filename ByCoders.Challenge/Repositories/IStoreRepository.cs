using ByCoders.Challenge.Models;

namespace ByCoders.Challenge.Repositories;

public interface IStoreRepository
{
    Task<Store> GetOrCreateAsync(string name, string owner);
}

