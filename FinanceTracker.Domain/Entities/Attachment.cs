using FinanceTracker.Domain.Common;

namespace FinanceTracker.Domain.Entities;

public sealed class Attachment : WorkspaceEntity
{
    public Guid? TransactionId { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string ContentType { get; set; } = "application/octet-stream";
    public string StorageKey { get; set; } = string.Empty;
    public long SizeInBytes { get; set; }
}
