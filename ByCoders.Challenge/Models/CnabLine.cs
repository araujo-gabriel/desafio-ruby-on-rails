namespace ByCoders.Challenge.Models;

public sealed class CnabLine
{
    public int Type { get; private set; } 
    public string Date { get; private set; } = string.Empty;
    public string Value { get; private set; } = string.Empty;
    public string Cpf { get; private set; } = string.Empty;
    public string Card { get; private set; } = string.Empty;
    public string Time { get; private set; } = string.Empty; 
    public string StoreOwner { get; private set; } = string.Empty;
    public string StoreName { get; private set; } = string.Empty;
    
    public static CnabLine Parse(string line)
    {
        if (string.IsNullOrWhiteSpace(line))
        {
            throw new ArgumentException("Invalid CNAB line format. Line is null or empty.");
        }

        line = line.TrimEnd('\r', '\n');
        
        if (line.Length < 80)
        {
            throw new ArgumentException($"Invalid CNAB line format. Expected at least 80 characters, got {line.Length}.");
        }
        
        if (line.Length < 81)
        {
            line = line.PadRight(81);
        }

        return new CnabLine
        {
            Type = int.Parse(line.Substring(0, 1)),
            Date = line.Substring(1, 8),
            Value = line.Substring(9, 10),
            Cpf = line.Substring(19, 11),
            Card = line.Substring(30, 12),
            Time = line.Substring(42, 6),
            StoreOwner = line.Substring(48, 14).Trim(),
            StoreName = line.Substring(62, Math.Min(19, line.Length - 62)).Trim()
        };
    }
    

    public decimal GetNormalizedValue()
    {
        if (long.TryParse(Value, out var rawValue))
        {
            return rawValue / 100.00m;
        }
        return 0m;
    }

    public DateTime GetDate()
    {
        if (Date.Length == 8 &&
            int.TryParse(Date.AsSpan(0, 4), out var year) &&
            int.TryParse(Date.AsSpan(4, 2), out var month) &&
            int.TryParse(Date.AsSpan(6, 2), out var day))
        {
            return new DateTime(year, month, day);
        }
        throw new FormatException($"Invalid date format: {Date}");
    }
    

    public TimeSpan GetTime()
    {
        if (Time.Length == 6 &&
            int.TryParse(Time.AsSpan(0, 2), out var hour) &&
            int.TryParse(Time.AsSpan(2, 2), out var minute) &&
            int.TryParse(Time.AsSpan(4, 2), out var second))
        {
            return new TimeSpan(hour, minute, second);
        }
        throw new FormatException($"Invalid time format: {Time}");
    }
}

