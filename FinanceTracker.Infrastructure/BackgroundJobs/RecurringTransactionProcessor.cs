using FinanceTracker.Domain.Entities;
using FinanceTracker.Domain.Enums;
using FinanceTracker.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace FinanceTracker.Infrastructure.BackgroundJobs;

public sealed class RecurringTransactionProcessor(IServiceProvider serviceProvider, ILogger<RecurringTransactionProcessor> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = serviceProvider.CreateScope();
                var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

                var dueTransactions = await dbContext.RecurringTransactions
                    .Where(x => x.IsActive && x.NextOccurrenceUtc <= DateTime.UtcNow)
                    .ToListAsync(stoppingToken);

                foreach (var recurring in dueTransactions)
                {
                    var exists = await dbContext.Transactions.AnyAsync(
                        x => x.RecurringTransactionId == recurring.Id && x.OccurredAtUtc == recurring.NextOccurrenceUtc,
                        stoppingToken);

                    if (!exists)
                    {
                        dbContext.Transactions.Add(new Transaction
                        {
                            WorkspaceId = recurring.WorkspaceId,
                            AccountId = recurring.AccountId,
                            CategoryId = recurring.CategoryId,
                            TransferAccountId = recurring.TransferAccountId,
                            RecurringTransactionId = recurring.Id,
                            Type = recurring.Type,
                            Amount = recurring.Amount,
                            CurrencyCode = recurring.CurrencyCode,
                            BaseAmount = recurring.BaseAmount,
                            BaseCurrencyCode = recurring.BaseCurrencyCode,
                            AppliedRate = recurring.Amount == 0m ? 1m : recurring.BaseAmount / recurring.Amount,
                            OccurredAtUtc = recurring.NextOccurrenceUtc,
                            Description = recurring.Title
                        });
                    }

                    recurring.LastGeneratedAtUtc = DateTime.UtcNow;
                    recurring.NextOccurrenceUtc = recurring.Interval switch
                    {
                        RecurringInterval.Daily => recurring.NextOccurrenceUtc.AddDays(1),
                        RecurringInterval.Weekly => recurring.NextOccurrenceUtc.AddDays(7),
                        RecurringInterval.Monthly => recurring.NextOccurrenceUtc.AddMonths(1),
                        RecurringInterval.Yearly => recurring.NextOccurrenceUtc.AddYears(1),
                        _ => recurring.NextOccurrenceUtc.AddMonths(1)
                    };
                }

                if (dueTransactions.Count > 0)
                {
                    await dbContext.SaveChangesAsync(stoppingToken);
                }
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Error while generating recurring transactions.");
            }

            await Task.Delay(TimeSpan.FromMinutes(5), stoppingToken);
        }
    }
}
