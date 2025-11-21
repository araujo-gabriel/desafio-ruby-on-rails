namespace ByCoders.Challenge.Models;

/// <summary>
/// ViewModel representing a store with its calculated balance
/// </summary>
public class StoreBalance
{
    public int StoreId { get; set; }
    public string StoreName { get; set; } = string.Empty;
    public string StoreOwner { get; set; } = string.Empty;
    public decimal TotalEntries { get; set; }
    public decimal TotalExits { get; set; }
    public decimal Balance => TotalEntries - TotalExits;
    public int TransactionCount { get; set; }
    public List<Transaction> Transactions { get; set; } = new();
}

