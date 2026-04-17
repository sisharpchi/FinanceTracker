using FinanceTracker.Domain.Common;
using FinanceTracker.Domain.Enums;

namespace FinanceTracker.Domain.Entities;

public sealed class ImportJob : WorkspaceEntity
{
    public string FileName { get; set; } = string.Empty;
    public string CsvContent { get; set; } = string.Empty;
    public ImportJobStatus Status { get; set; } = ImportJobStatus.Pending;
    public int ProcessedRows { get; set; }
    public int ImportedRows { get; set; }
    public string? ErrorMessage { get; set; }
    public DateTime? StartedAtUtc { get; set; }
    public DateTime? CompletedAtUtc { get; set; }
}
