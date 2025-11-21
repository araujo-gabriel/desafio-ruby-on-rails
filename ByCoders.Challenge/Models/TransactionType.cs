namespace ByCoders.Challenge.Models;

public sealed class TransactionType
{
    public int Id { get; set; }
    public int TypeCode { get; set; }
    public string Description { get; set; } = string.Empty;
    public string Nature { get; set; } = string.Empty; 
    public char Sign { get; set; } 
}

