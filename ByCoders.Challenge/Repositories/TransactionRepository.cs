using Dapper;
using Npgsql;
using ByCoders.Challenge.Models;

namespace ByCoders.Challenge.Repositories;

public class TransactionRepository : ITransactionRepository
{
    private readonly string _connectionString;

    public TransactionRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
    }

    private NpgsqlConnection GetConnection() => new(_connectionString);

    public async Task<IEnumerable<Transaction>> GetByStoreIdAsync(int storeId)
    {
        using var connection = GetConnection();
        const string sql = @"
            SELECT 
                t.id AS Id,
                t.type_id AS TypeId,
                t.store_id AS StoreId,
                t.transaction_date AS TransactionDate,
                t.transaction_time AS TransactionTime,
                t.value AS Value,
                t.cpf AS Cpf,
                t.card AS Card,
                t.created_at AS CreatedAt,
                tt.id AS Id,
                tt.type_code AS TypeCode,
                tt.description AS Description,
                tt.nature AS Nature,
                tt.sign AS Sign,
                s.id AS Id,
                s.name AS Name,
                s.owner AS Owner,
                s.created_at AS CreatedAt
            FROM transactions t
            INNER JOIN transaction_types tt ON t.type_id = tt.id
            INNER JOIN stores s ON t.store_id = s.id
            WHERE t.store_id = @StoreId
            ORDER BY t.transaction_date DESC, t.transaction_time DESC";

        return await connection.QueryAsync<Transaction, TransactionType, Store, Transaction>(
            sql,
            (transaction, transactionType, store) =>
            {
                transaction.Type = transactionType;
                transaction.Store = store;
                return transaction;
            },
            new { StoreId = storeId },
            splitOn: "Id,Id"
        );
    }

    public async Task<int> InsertAsync(Transaction transaction)
    {
        using var connection = GetConnection();
        const string sql = @"
            INSERT INTO transactions (type_id, store_id, transaction_date, transaction_time, value, cpf, card, created_at)
            VALUES (@TypeId, @StoreId, @TransactionDate, @TransactionTime, @Value, @Cpf, @Card, @CreatedAt)
            RETURNING id";

        return await connection.QuerySingleAsync<int>(sql, new
        {
            transaction.TypeId,
            transaction.StoreId,
            transaction.TransactionDate,
            transaction.TransactionTime,
            transaction.Value,
            transaction.Cpf,
            transaction.Card,
            CreatedAt = DateTime.UtcNow
        });
    }

    public async Task<IEnumerable<StoreBalance>> GetStoreBalancesSummaryAsync()
    {
        using var connection = GetConnection();
        
        const string sql = @"
            SELECT 
                s.id as StoreId,
                s.name as StoreName,
                s.owner as StoreOwner,
                COALESCE(SUM(CASE WHEN tt.sign = '+' THEN t.value ELSE 0 END), 0) as TotalEntries,
                COALESCE(SUM(CASE WHEN tt.sign = '-' THEN t.value ELSE 0 END), 0) as TotalExits,
                COUNT(t.id) as TransactionCount
            FROM stores s
            LEFT JOIN transactions t ON s.id = t.store_id
            LEFT JOIN transaction_types tt ON t.type_id = tt.id
            GROUP BY s.id, s.name, s.owner
            ORDER BY s.name";

        return await connection.QueryAsync<StoreBalance>(sql);
    }
  
}

