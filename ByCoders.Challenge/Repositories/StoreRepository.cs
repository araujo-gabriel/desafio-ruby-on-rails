using Dapper;
using Npgsql;
using ByCoders.Challenge.Models;

namespace ByCoders.Challenge.Repositories;

public class StoreRepository : IStoreRepository
{
    private readonly string _connectionString;

    public StoreRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
    }

    private NpgsqlConnection GetConnection() => new NpgsqlConnection(_connectionString);

    public async Task<Store> GetOrCreateAsync(string name, string owner)
    {
        using var connection = GetConnection();
        
        const string selectSql = "SELECT id, name, owner, created_at FROM stores WHERE name = @Name AND owner = @Owner";
        var store = await connection.QueryFirstOrDefaultAsync<Store>(selectSql, new { Name = name, Owner = owner });
        
        if (store != null)
        {
            return store;
        }
        
        const string insertSql = @"
            INSERT INTO stores (name, owner, created_at) 
            VALUES (@Name, @Owner, @CreatedAt) 
            RETURNING id, name, owner, created_at";
        
        return await connection.QuerySingleAsync<Store>(insertSql, new 
        { 
            Name = name, 
            Owner = owner, 
            CreatedAt = DateTime.UtcNow 
        });
    }
}

