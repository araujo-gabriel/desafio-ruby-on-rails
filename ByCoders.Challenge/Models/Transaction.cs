using System.Text.Json.Serialization;

namespace ByCoders.Challenge.Models;

public class Transaction
{
    public int Id { get; set; }
    public int TypeId { get; set; }
    public int StoreId { get; set; }
    public DateTime TransactionDate { get; set; }
    
    [JsonIgnore]
    public TimeSpan TransactionTime { get; set; }
    
    [JsonPropertyName("transactionTime")]
    public string TransactionTimeFormatted => TransactionTime.ToString(@"hh\:mm\:ss");
    
    public decimal Value { get; set; }
    public string Cpf { get; set; } = string.Empty;
    public string Card { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    
    public TransactionType? Type { get; set; }
    public Store? Store { get; set; }
}

