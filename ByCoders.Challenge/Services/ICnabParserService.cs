using ByCoders.Challenge.Models;

namespace ByCoders.Challenge.Services;

public interface ICnabParserService
{
    Task<List<CnabLine>> ParseFileAsync(Stream fileStream);
}

