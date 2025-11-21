using ByCoders.Challenge.Models;
using System.Text;

namespace ByCoders.Challenge.Services;

public class CnabParserService : ICnabParserService
{
    private readonly ILogger<CnabParserService> _logger;

    public CnabParserService(ILogger<CnabParserService> logger)
    {
        _logger = logger;
    }

    public async Task<List<CnabLine>> ParseFileAsync(Stream fileStream)
    {
        var lines = new List<CnabLine>();
        var lineNumber = 0;

        using var reader = new StreamReader(fileStream, Encoding.UTF8);
        
        while (!reader.EndOfStream)
        {
            lineNumber++;
            var line = await reader.ReadLineAsync();
            
            if (string.IsNullOrWhiteSpace(line))
            {
                _logger.LogWarning("Skipping empty line at line number {LineNumber}", lineNumber);
                continue;
            }

            try
            {
                if (ValidateFormat(line))
                {
                    var cnabLine = CnabLine.Parse(line);
                    lines.Add(cnabLine);
                    _logger.LogDebug("Successfully parsed line {LineNumber}", lineNumber);
                }
                else
                {
                    _logger.LogWarning("Invalid format at line {LineNumber}: {Line}", lineNumber, line);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error parsing line {LineNumber}: {Line}", lineNumber, line);
                throw new InvalidOperationException($"Error parsing line {lineNumber}: {ex.Message}", ex);
            }
        }

        _logger.LogInformation("Successfully parsed {Count} lines from CNAB file", lines.Count);
        return lines;
    }

    private bool ValidateFormat(string line)
    {
        if (string.IsNullOrWhiteSpace(line))
            return false;

        line = line.TrimEnd('\r', '\n');

        if (line.Length < 80)
        {
            _logger.LogWarning("Line too short: {Length} characters (expected at least 80)", line.Length);
            return false;
        }

        if (!char.IsDigit(line[0]))
        {
            _logger.LogWarning("Invalid transaction type at position 0: {Char}", line[0]);
            return false;
        }

        var typeCode = int.Parse(line.Substring(0, 1));
        if (typeCode < 1 || typeCode > 9)
        {
            _logger.LogWarning("Transaction type out of range (1-9): {Type}", typeCode);
            return false;
        }

        var dateStr = line.Substring(1, 8);
        if (!dateStr.All(char.IsDigit))
        {
            _logger.LogWarning("Invalid date format at positions 2-9: {Date}", dateStr);
            return false;
        }

        var valueStr = line.Substring(9, 10);
        if (!valueStr.All(char.IsDigit))
        {
            _logger.LogWarning("Invalid value format at positions 10-19: {Value}", valueStr);
            return false;
        }

        return true;
    }
}

