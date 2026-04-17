using FinanceTracker.Domain.Common;

namespace FinanceTracker.Domain.Entities;

public sealed class Workspace : AuditableEntity
{
    public string Name { get; set; } = string.Empty;
    public string BaseCurrencyCode { get; set; } = "USD";
    public ICollection<WorkspaceMember> Members { get; set; } = new List<WorkspaceMember>();
}
