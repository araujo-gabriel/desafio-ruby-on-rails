using ByCoders.Challenge.Models;
using ByCoders.Challenge.Repositories;

namespace ByCoders.Challenge.Services;

public class TransactionService : ITransactionService
{
    private readonly ICnabParserService _parserService;
    private readonly ITransactionRepository _transactionRepository;
    private readonly IStoreRepository _storeRepository;
    private readonly ITransactionTypeRepository _transactionTypeRepository;
    private readonly ILogger<TransactionService> _logger;

    public TransactionService(
        ICnabParserService parserService,
        ITransactionRepository transactionRepository,
        IStoreRepository storeRepository,
        ITransactionTypeRepository transactionTypeRepository,
        ILogger<TransactionService> logger)
    {
        _parserService = parserService;
        _transactionRepository = transactionRepository;
        _storeRepository = storeRepository;
        _transactionTypeRepository = transactionTypeRepository;
        _logger = logger;
    }

    public async Task<int> ImportCnabFileAsync(Stream fileStream)
    {
        _logger.LogInformation("Starting CNAB file import");

        var cnabLines = await _parserService.ParseFileAsync(fileStream);

        _logger.LogInformation("Parsed {Count} lines from CNAB file", cnabLines.Count);

        var importedCount = 0;

        foreach (var line in cnabLines)
        {
            try
            {
                var store = await _storeRepository.GetOrCreateAsync(line.StoreName, line.StoreOwner);

                var transactionType = await _transactionTypeRepository.GetByCodeAsync(line.Type);

                if (transactionType == null)
                {
                    _logger.LogWarning("Transaction type {Type} not found in database", line.Type);
                    continue;
                }

                var transaction = new Transaction
                {
                    TypeId = transactionType.Id,
                    StoreId = store.Id,
                    TransactionDate = line.GetDate(),
                    TransactionTime = line.GetTime(),
                    Value = line.GetNormalizedValue(),
                    Cpf = line.Cpf,
                    Card = line.Card
                };

                await _transactionRepository.InsertAsync(transaction);

                importedCount++;

                _logger.LogDebug("Imported transaction for store {StoreName}, value {Value}", 
                    store.Name, transaction.Value);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error importing transaction: {Error}", ex.Message);
                throw;
            }
        }

        _logger.LogInformation("Successfully imported {Count} transactions", importedCount);
        return importedCount;
    }

    public async Task<IEnumerable<StoreBalance>> GetStoreBalancesSummaryAsync()
    {
        return await _transactionRepository.GetStoreBalancesSummaryAsync();
    }

    public async Task<IEnumerable<Transaction>> GetTransactionsByStoreIdAsync(int storeId)
    {
        return await _transactionRepository.GetByStoreIdAsync(storeId);
    }
}

