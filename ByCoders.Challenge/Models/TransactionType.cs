namespace ByCoders.Challenge.Models;

public class TransactionType
{
    public int Id { get; set; }
    public int TypeCode { get; set; }
    public string Description { get; set; } = string.Empty;
    public string Nature { get; set; } = string.Empty; // "Entrada" or "Saída"
    public char Sign { get; set; } // '+' or '-'
}

