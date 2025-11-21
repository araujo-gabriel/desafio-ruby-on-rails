using Dapper;
using Npgsql;
using ByCoders.Challenge.Models;

namespace ByCoders.Challenge.Repositories;

public class TransactionTypeRepository : ITransactionTypeRepository
{
    private readonly string _connectionString;

    public TransactionTypeRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
    }

    private NpgsqlConnection GetConnection() => new NpgsqlConnection(_connectionString);

    public async Task<TransactionType?> GetByCodeAsync(int code)
    {
        using var connection = GetConnection();
        const string sql = "SELECT id, type_code, description, nature, sign FROM transaction_types WHERE type_code = @Code";
        return await connection.QueryFirstOrDefaultAsync<TransactionType>(sql, new { Code = code });
    }
}

