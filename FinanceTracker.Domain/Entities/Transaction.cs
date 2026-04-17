using FinanceTracker.Domain.Common;
using FinanceTracker.Domain.Enums;

namespace FinanceTracker.Domain.Entities;

public sealed class Transaction : WorkspaceEntity
{
    public Guid AccountId { get; set; }
    public Guid? CategoryId { get; set; }
    public Guid? TransferAccountId { get; set; }
    public Guid? RecurringTransactionId { get; set; }
    public Guid? ExchangeRateId { get; set; }
    public TransactionType Type { get; set; }
    public decimal Amount { get; set; }
    public string CurrencyCode { get; set; } = "USD";
    public decimal BaseAmount { get; set; }
    public string BaseCurrencyCode { get; set; } = "USD";
    public decimal AppliedRate { get; set; } = 1m;
    public DateTime OccurredAtUtc { get; set; } = DateTime.UtcNow;
    public string Description { get; set; } = string.Empty;
    public string? Tags { get; set; }
    public Account? Account { get; set; }
    public Category? Category { get; set; }
    public ICollection<TransactionSplit> Splits { get; set; } = new List<TransactionSplit>();
}
