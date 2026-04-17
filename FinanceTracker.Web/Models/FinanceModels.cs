using System.ComponentModel.DataAnnotations;

namespace FinanceTracker.Web.Models;

public sealed record PagedResult<T>(IReadOnlyCollection<T> Items, int Page, int PageSize, int TotalCount);
public sealed record AccountResponse(Guid Id, string Name, string CurrencyCode, int Type, decimal OpeningBalance, decimal CurrentBalance, bool IsArchived);
public sealed record CategoryResponse(Guid Id, string Name, int Type, string? ColorHex, bool IsArchived);
public sealed record TransactionResponse(Guid Id, Guid AccountId, Guid? CategoryId, Guid? TransferAccountId, int Type, decimal Amount, string CurrencyCode, decimal BaseAmount, string BaseCurrencyCode, decimal AppliedRate, DateTime OccurredAtUtc, string Description, string? Tags);
public sealed record BudgetResponse(Guid Id, string Name, Guid? CategoryId, int Interval, decimal LimitAmount, string CurrencyCode, DateOnly StartDate, bool IsActive, decimal ActualAmount);
public sealed record SavingsGoalResponse(Guid Id, string Name, decimal TargetAmount, decimal CurrentAmount, string CurrencyCode, DateOnly? TargetDate, bool IsCompleted, decimal ProgressPercentage);
public sealed record RecurringTransactionResponse(Guid Id, string Title, Guid AccountId, Guid? CategoryId, Guid? TransferAccountId, int Type, decimal Amount, string CurrencyCode, decimal BaseAmount, string BaseCurrencyCode, int Interval, DateTime NextOccurrenceUtc, DateTime? LastGeneratedAtUtc, bool IsActive);
public sealed record AttachmentResponse(Guid Id, Guid? TransactionId, string FileName, string ContentType, string StorageKey, long SizeInBytes);
public sealed record AttachmentUploadLinkResponse(Guid AttachmentId, string StorageKey, string UploadUrl);
public sealed record ImportJobResponse(Guid Id, string FileName, string Status, int ProcessedRows, int ImportedRows, string? ErrorMessage, DateTime? StartedAtUtc, DateTime? CompletedAtUtc);
public sealed record ExchangeRateResponse(Guid Id, string SourceCurrencyCode, string TargetCurrencyCode, decimal Rate, DateOnly EffectiveDate);
public sealed record DashboardSummaryResponse(decimal TotalIncome, decimal TotalExpenses, decimal NetAmount, decimal BudgetUsage, decimal SavingsProgress);
public sealed record CategoryBreakdownItem(string CategoryName, decimal TotalAmount);
public sealed record MonthlySummaryItem(int Year, int Month, decimal Income, decimal Expenses);
public sealed record AccountBalanceItem(Guid AccountId, string AccountName, decimal CurrentBalance, string CurrencyCode);
public sealed record BudgetActualItem(Guid BudgetId, string BudgetName, decimal LimitAmount, decimal ActualAmount, string CurrencyCode);

public sealed class TransactionFilterModel
{
    public Guid? AccountId { get; set; }
    public Guid? CategoryId { get; set; }
    public int? Type { get; set; }
    public DateTime? FromUtc { get; set; }
    public DateTime? ToUtc { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 25;
}

public sealed class PagedTableState
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 25;
    public int TotalCount { get; set; }
}

public sealed class AccountEditModel
{
    public Guid? Id { get; set; }
    [Required] public string Name { get; set; } = string.Empty;
    [Required, StringLength(3, MinimumLength = 3)] public string CurrencyCode { get; set; } = "USD";
    [Required] public int Type { get; set; } = 2;
    public decimal OpeningBalance { get; set; }
    public bool IsArchived { get; set; }
}

public sealed class CategoryEditModel
{
    public Guid? Id { get; set; }
    [Required] public string Name { get; set; } = string.Empty;
    [Required] public int Type { get; set; } = 2;
    public string? ColorHex { get; set; } = "#6c757d";
    public bool IsArchived { get; set; }
}

public sealed class TransactionEditModel
{
    public Guid? Id { get; set; }
    [Required] public Guid AccountId { get; set; }
    public Guid? CategoryId { get; set; }
    public Guid? TransferAccountId { get; set; }
    public int Type { get; set; } = 2;
    public decimal Amount { get; set; }
    [Required, StringLength(3, MinimumLength = 3)] public string CurrencyCode { get; set; } = "USD";
    public DateTime OccurredAtUtc { get; set; } = DateTime.UtcNow;
    public string Description { get; set; } = string.Empty;
    public string? Tags { get; set; }
}

public sealed class BudgetEditModel
{
    public Guid? Id { get; set; }
    [Required] public string Name { get; set; } = string.Empty;
    public Guid? CategoryId { get; set; }
    [Required] public int Interval { get; set; } = 1;
    public decimal LimitAmount { get; set; }
    [Required, StringLength(3, MinimumLength = 3)] public string CurrencyCode { get; set; } = "USD";
    public DateOnly StartDate { get; set; } = DateOnly.FromDateTime(DateTime.UtcNow);
    public bool IsActive { get; set; } = true;
}

public sealed class SavingsGoalEditModel
{
    public Guid? Id { get; set; }
    [Required] public string Name { get; set; } = string.Empty;
    public decimal TargetAmount { get; set; }
    public decimal CurrentAmount { get; set; }
    [Required, StringLength(3, MinimumLength = 3)] public string CurrencyCode { get; set; } = "USD";
    public DateOnly? TargetDate { get; set; }
    public bool IsCompleted { get; set; }
}

public sealed class RecurringTransactionEditModel
{
    public Guid? Id { get; set; }
    [Required] public string Title { get; set; } = string.Empty;
    [Required] public Guid AccountId { get; set; }
    public Guid? CategoryId { get; set; }
    public Guid? TransferAccountId { get; set; }
    [Required] public int Type { get; set; } = 2;
    public decimal Amount { get; set; }
    [Required, StringLength(3, MinimumLength = 3)] public string CurrencyCode { get; set; } = "USD";
    [Required] public int Interval { get; set; } = 3;
    public DateTime NextOccurrenceUtc { get; set; } = DateTime.UtcNow.Date;
    public bool IsActive { get; set; } = true;
}

public sealed class ExchangeRateEditModel
{
    [Required, StringLength(3, MinimumLength = 3)] public string SourceCurrencyCode { get; set; } = "USD";
    [Required, StringLength(3, MinimumLength = 3)] public string TargetCurrencyCode { get; set; } = "USD";
    public decimal Rate { get; set; } = 1m;
    public DateOnly EffectiveDate { get; set; } = DateOnly.FromDateTime(DateTime.UtcNow);
}

public sealed class ImportJobCreateModel
{
    [Required] public string FileName { get; set; } = "transactions.csv";
    [Required] public string CsvContent { get; set; } = "Date,Description,Amount,Type,Currency";
}

public sealed class AttachmentCreateModel
{
    public Guid? TransactionId { get; set; }
    [Required] public string FileName { get; set; } = string.Empty;
    [Required] public string ContentType { get; set; } = "application/octet-stream";
    public long SizeInBytes { get; set; }
}
