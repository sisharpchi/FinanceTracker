using FinanceTracker.Domain.Common;

namespace FinanceTracker.Domain.Entities;

public sealed class SavingsGoal : WorkspaceEntity
{
    public string Name { get; set; } = string.Empty;
    public decimal TargetAmount { get; set; }
    public decimal CurrentAmount { get; set; }
    public string CurrencyCode { get; set; } = "USD";
    public DateOnly? TargetDate { get; set; }
    public bool IsCompleted { get; set; }
}
