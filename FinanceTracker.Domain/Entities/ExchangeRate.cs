using FinanceTracker.Domain.Common;

namespace FinanceTracker.Domain.Entities;

public sealed class ExchangeRate : WorkspaceEntity
{
    public string SourceCurrencyCode { get; set; } = "USD";
    public string TargetCurrencyCode { get; set; } = "USD";
    public decimal Rate { get; set; } = 1m;
    public DateOnly EffectiveDate { get; set; } = DateOnly.FromDateTime(DateTime.UtcNow);
}
