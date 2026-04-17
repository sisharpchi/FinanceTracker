using FinanceTracker.Domain.Common;
using FinanceTracker.Domain.Enums;

namespace FinanceTracker.Domain.Entities;

public sealed class Account : WorkspaceEntity
{
    public string Name { get; set; } = string.Empty;
    public string CurrencyCode { get; set; } = "USD";
    public AccountType Type { get; set; } = AccountType.Bank;
    public decimal OpeningBalance { get; set; }
    public decimal CurrentBalance { get; set; }
    public bool IsArchived { get; set; }
}
