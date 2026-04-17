using FinanceTracker.Domain.Enums;

namespace FinanceTracker.Application.Features.Imports;

public sealed record CreateImportJobRequest(string FileName, string CsvContent);
public sealed record ImportJobResponse(Guid Id, string FileName, ImportJobStatus Status, int ProcessedRows, int ImportedRows, string? ErrorMessage, DateTime? StartedAtUtc, DateTime? CompletedAtUtc);
