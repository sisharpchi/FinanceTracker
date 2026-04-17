using FinanceTracker.Domain.Common;
using FinanceTracker.Domain.Enums;

namespace FinanceTracker.Domain.Entities;

public sealed class Budget : WorkspaceEntity
{
    public string Name { get; set; } = string.Empty;
    public Guid? CategoryId { get; set; }
    public BudgetInterval Interval { get; set; } = BudgetInterval.Monthly;
    public decimal LimitAmount { get; set; }
    public string CurrencyCode { get; set; } = "USD";
    public DateOnly StartDate { get; set; } = DateOnly.FromDateTime(DateTime.UtcNow);
    public bool IsActive { get; set; } = true;
}
