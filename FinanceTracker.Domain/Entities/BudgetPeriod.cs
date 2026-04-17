using FinanceTracker.Domain.Common;

namespace FinanceTracker.Domain.Entities;

public sealed class BudgetPeriod : AuditableEntity
{
    public Guid BudgetId { get; set; }
    public DateOnly PeriodStart { get; set; }
    public DateOnly PeriodEnd { get; set; }
    public decimal PlannedAmount { get; set; }
    public decimal ActualAmount { get; set; }
    public Budget? Budget { get; set; }
}
