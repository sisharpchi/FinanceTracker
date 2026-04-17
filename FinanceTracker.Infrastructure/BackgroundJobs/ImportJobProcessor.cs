using FinanceTracker.Domain.Entities;
using FinanceTracker.Domain.Enums;
using FinanceTracker.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace FinanceTracker.Infrastructure.BackgroundJobs;

public sealed class ImportJobProcessor(IServiceProvider serviceProvider, ILogger<ImportJobProcessor> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = serviceProvider.CreateScope();
                var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                var pendingJobs = await dbContext.ImportJobs
                    .Where(x => x.Status == ImportJobStatus.Pending)
                    .ToListAsync(stoppingToken);

                foreach (var job in pendingJobs)
                {
                    job.Status = ImportJobStatus.Processing;
                    job.StartedAtUtc = DateTime.UtcNow;

                    var account = await dbContext.Accounts.Where(x => x.WorkspaceId == job.WorkspaceId).OrderBy(x => x.Name).FirstOrDefaultAsync(stoppingToken);
                    var workspace = await dbContext.Workspaces.FirstAsync(x => x.Id == job.WorkspaceId, stoppingToken);
                    if (account is null)
                    {
                        job.Status = ImportJobStatus.Failed;
                        job.ErrorMessage = "At least one account is required before importing CSV transactions.";
                        job.CompletedAtUtc = DateTime.UtcNow;
                        continue;
                    }

                    var lines = job.CsvContent.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                    foreach (var line in lines.Skip(1))
                    {
                        var parts = line.Split(',');
                        if (parts.Length < 4)
                        {
                            continue;
                        }

                        var occurredAt = DateTime.TryParse(parts[0], out var parsedDate) ? DateTime.SpecifyKind(parsedDate, DateTimeKind.Utc) : DateTime.UtcNow;
                        var amount = decimal.TryParse(parts[2], out var parsedAmount) ? parsedAmount : 0m;
                        var type = Enum.TryParse<TransactionType>(parts[3], true, out var parsedType) ? parsedType : TransactionType.Expense;
                        var currency = parts.Length > 4 && !string.IsNullOrWhiteSpace(parts[4]) ? parts[4].ToUpperInvariant() : workspace.BaseCurrencyCode;
                        var baseAmount = amount;

                        dbContext.Transactions.Add(new Transaction
                        {
                            WorkspaceId = job.WorkspaceId,
                            AccountId = account.Id,
                            Type = type,
                            Amount = amount,
                            CurrencyCode = currency,
                            BaseAmount = baseAmount,
                            BaseCurrencyCode = workspace.BaseCurrencyCode,
                            AppliedRate = currency == workspace.BaseCurrencyCode ? 1m : 1m,
                            OccurredAtUtc = occurredAt,
                            Description = parts[1]
                        });

                        job.ProcessedRows++;
                        job.ImportedRows++;
                    }

                    job.Status = ImportJobStatus.Completed;
                    job.CompletedAtUtc = DateTime.UtcNow;
                }

                if (pendingJobs.Count > 0)
                {
                    await dbContext.SaveChangesAsync(stoppingToken);
                }
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Error while processing import jobs.");
            }

            await Task.Delay(TimeSpan.FromMinutes(2), stoppingToken);
        }
    }
}
