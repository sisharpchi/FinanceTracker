using FinanceTracker.Domain.Common;
using FinanceTracker.Domain.Enums;

namespace FinanceTracker.Domain.Entities;

public sealed class RecurringTransaction : WorkspaceEntity
{
    public string Title { get; set; } = string.Empty;
    public Guid AccountId { get; set; }
    public Guid? CategoryId { get; set; }
    public Guid? TransferAccountId { get; set; }
    public TransactionType Type { get; set; }
    public decimal Amount { get; set; }
    public string CurrencyCode { get; set; } = "USD";
    public decimal BaseAmount { get; set; }
    public string BaseCurrencyCode { get; set; } = "USD";
    public RecurringInterval Interval { get; set; } = RecurringInterval.Monthly;
    public DateTime NextOccurrenceUtc { get; set; } = DateTime.UtcNow.Date;
    public DateTime? LastGeneratedAtUtc { get; set; }
    public bool IsActive { get; set; } = true;
}
