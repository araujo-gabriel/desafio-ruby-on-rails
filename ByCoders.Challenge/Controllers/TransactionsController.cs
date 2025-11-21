using ByCoders.Challenge.Models;
using ByCoders.Challenge.Services;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace ByCoders.Challenge.Controllers;

public class TransactionsController : Controller
{
    private readonly ITransactionService _transactionService;
    private readonly ILogger<TransactionsController> _logger;
    private readonly IConfiguration _configuration;

    public TransactionsController(
        ITransactionService transactionService,
        ILogger<TransactionsController> logger,
        IConfiguration configuration)
    {
        _transactionService = transactionService;
        _logger = logger;
        _configuration = configuration;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        try
        {
            var storeBalances = await _transactionService.GetStoreBalancesSummaryAsync();
            return View(storeBalances);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading transactions index");
            TempData["Error"] = "Error loading transactions: " + ex.Message;
            return View(new List<ByCoders.Challenge.Models.StoreBalance>());
        }
    }

    [HttpGet("Transactions/Store/{storeId}/Transactions")]
    public async Task<IActionResult> GetStoreTransactions(int storeId)
    {
        try
        {
            var transactions = await _transactionService.GetTransactionsByStoreIdAsync(storeId);
            return Json(transactions);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading transactions for store {StoreId}", storeId);
            return StatusCode(500, new { error = ex.Message });
        }
    }

    [HttpGet]
    public IActionResult Upload()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Upload(IFormFile file)
    {
        (bool flowControl, IActionResult value) = IsValidRequest(file);

        if (!flowControl)
            return value;

        try
        {
            using var stream = file.OpenReadStream();
            var importedCount = await _transactionService.ImportCnabFileAsync(stream);

            TempData["Success"] = $"File imported successfully! {importedCount} transactions processed.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing CNAB file upload");
            ModelState.AddModelError("", $"Error processing file: {ex.Message}");
            return View();
        }
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
    private (bool flowControl, IActionResult value) IsValidRequest(IFormFile file)
    {
        if (file == null || file.Length == 0)
        {
            ModelState.AddModelError("", "Please select a file to upload.");
            return (flowControl: false, value: View());
        }

        var allowedExtensions = _configuration.GetSection("FileUpload:AllowedExtensions").Get<string[]>()
            ?? [".txt", ".cnab"];

        var fileExtension = Path.GetExtension(file.FileName).ToLowerInvariant();

        if (!allowedExtensions.Contains(fileExtension))
        {
            ModelState.AddModelError("", $"File extension not allowed. Use: {string.Join(", ", allowedExtensions)}");
            return (flowControl: false, value: View());
        }

        var maxFileSize = _configuration.GetValue<long>("FileUpload:MaxFileSizeInBytes", 10485760); 
        if (file.Length > maxFileSize)
        {
            ModelState.AddModelError("", $"File too large. Maximum size: {maxFileSize / 1024 / 1024}MB");
            return (flowControl: false, value: View());
        }

        return (flowControl: true, value: null);
    }


}

