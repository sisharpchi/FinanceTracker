using FinanceTracker.Domain.Common;

namespace FinanceTracker.Domain.Entities;

public sealed class TransactionSplit : AuditableEntity
{
    public Guid TransactionId { get; set; }
    public Guid? CategoryId { get; set; }
    public decimal Amount { get; set; }
    public decimal BaseAmount { get; set; }
    public string Notes { get; set; } = string.Empty;
    public Transaction? Transaction { get; set; }
    public Category? Category { get; set; }
}
