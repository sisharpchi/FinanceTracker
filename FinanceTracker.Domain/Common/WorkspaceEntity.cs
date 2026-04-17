namespace FinanceTracker.Domain.Common;

public abstract class WorkspaceEntity : AuditableEntity
{
    public Guid WorkspaceId { get; set; }
}
