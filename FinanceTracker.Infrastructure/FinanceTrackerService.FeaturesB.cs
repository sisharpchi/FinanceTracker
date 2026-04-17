using FinanceTracker.Application.Features.Attachments;
using FinanceTracker.Application.Features.Accounts;
using FinanceTracker.Application.Features.ExchangeRates;
using FinanceTracker.Application.Features.Imports;
using FinanceTracker.Application.Features.RecurringTransactions;
using FinanceTracker.Application.Features.Reports;
using FinanceTracker.Application.Features.SavingsGoals;
using FinanceTracker.Domain.Entities;
using FinanceTracker.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace FinanceTracker.Infrastructure;

public sealed partial class FinanceTrackerService
{
    public async Task<IReadOnlyCollection<RecurringTransactionResponse>> GetRecurringTransactionsAsync(Guid workspaceId, Guid userId, CancellationToken cancellationToken = default)
    {
        await workspaceAuthorizationService.EnsureMemberAsync(workspaceId, userId, cancellationToken);
        return await dbContext.RecurringTransactions.Where(x => x.WorkspaceId == workspaceId)
            .OrderBy(x => x.Title)
            .Select(x => new RecurringTransactionResponse(x.Id, x.Title, x.AccountId, x.CategoryId, x.TransferAccountId, x.Type, x.Amount, x.CurrencyCode, x.BaseAmount, x.BaseCurrencyCode, x.Interval, x.NextOccurrenceUtc, x.LastGeneratedAtUtc, x.IsActive))
            .ToListAsync(cancellationToken);
    }

    public async Task<RecurringTransactionResponse> CreateRecurringTransactionAsync(Guid workspaceId, Guid userId, CreateRecurringTransactionRequest request, CancellationToken cancellationToken = default)
    {
        await workspaceAuthorizationService.EnsureMemberAsync(workspaceId, userId, cancellationToken);
        var workspace = await dbContext.Workspaces.FirstAsync(x => x.Id == workspaceId, cancellationToken);
        var rate = await ResolveExchangeRateAsync(workspaceId, request.CurrencyCode, workspace.BaseCurrencyCode, null, request.NextOccurrenceUtc, cancellationToken);
        var recurring = new RecurringTransaction
        {
            WorkspaceId = workspaceId,
            Title = request.Title,
            AccountId = request.AccountId,
            CategoryId = request.CategoryId,
            TransferAccountId = request.TransferAccountId,
            Type = request.Type,
            Amount = request.Amount,
            CurrencyCode = request.CurrencyCode.ToUpperInvariant(),
            BaseAmount = decimal.Round(request.Amount * rate, 2, MidpointRounding.AwayFromZero),
            BaseCurrencyCode = workspace.BaseCurrencyCode,
            Interval = request.Interval,
            NextOccurrenceUtc = request.NextOccurrenceUtc,
            CreatedByUserId = userId
        };

        dbContext.RecurringTransactions.Add(recurring);
        await dbContext.SaveChangesAsync(cancellationToken);
        return MapRecurringTransaction(recurring);
    }

    public async Task<RecurringTransactionResponse> UpdateRecurringTransactionAsync(Guid workspaceId, Guid userId, Guid recurringTransactionId, UpdateRecurringTransactionRequest request, CancellationToken cancellationToken = default)
    {
        await workspaceAuthorizationService.EnsureMemberAsync(workspaceId, userId, cancellationToken);
        var workspace = await dbContext.Workspaces.FirstAsync(x => x.Id == workspaceId, cancellationToken);
        var recurring = await FindWorkspaceEntityAsync(dbContext.RecurringTransactions, workspaceId, recurringTransactionId, cancellationToken);
        var rate = await ResolveExchangeRateAsync(workspaceId, request.CurrencyCode, workspace.BaseCurrencyCode, null, request.NextOccurrenceUtc, cancellationToken);
        recurring.Title = request.Title;
        recurring.AccountId = request.AccountId;
        recurring.CategoryId = request.CategoryId;
        recurring.TransferAccountId = request.TransferAccountId;
        recurring.Type = request.Type;
        recurring.Amount = request.Amount;
        recurring.CurrencyCode = request.CurrencyCode.ToUpperInvariant();
        recurring.BaseAmount = decimal.Round(request.Amount * rate, 2, MidpointRounding.AwayFromZero);
        recurring.BaseCurrencyCode = workspace.BaseCurrencyCode;
        recurring.Interval = request.Interval;
        recurring.NextOccurrenceUtc = request.NextOccurrenceUtc;
        recurring.IsActive = request.IsActive;
        recurring.UpdatedAtUtc = DateTime.UtcNow;
        await dbContext.SaveChangesAsync(cancellationToken);
        return MapRecurringTransaction(recurring);
    }

    public async Task DeleteRecurringTransactionAsync(Guid workspaceId, Guid userId, Guid recurringTransactionId, CancellationToken cancellationToken = default)
    {
        await workspaceAuthorizationService.EnsureMemberAsync(workspaceId, userId, cancellationToken);
        var recurring = await FindWorkspaceEntityAsync(dbContext.RecurringTransactions, workspaceId, recurringTransactionId, cancellationToken);
        dbContext.RecurringTransactions.Remove(recurring);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<AttachmentUploadLinkResponse> CreateAttachmentAsync(Guid workspaceId, Guid userId, CreateAttachmentRequest request, CancellationToken cancellationToken = default)
    {
        await workspaceAuthorizationService.EnsureMemberAsync(workspaceId, userId, cancellationToken);
        var upload = attachmentStorageService.CreateUploadLink(workspaceId, request.FileName);
        var attachment = new Attachment
        {
            WorkspaceId = workspaceId,
            TransactionId = request.TransactionId,
            FileName = request.FileName,
            ContentType = request.ContentType,
            SizeInBytes = request.SizeInBytes,
            StorageKey = upload.StorageKey,
            CreatedByUserId = userId
        };

        dbContext.Attachments.Add(attachment);
        await dbContext.SaveChangesAsync(cancellationToken);
        return new AttachmentUploadLinkResponse(attachment.Id, attachment.StorageKey, upload.UploadUrl);
    }

    public async Task<IReadOnlyCollection<AttachmentResponse>> GetAttachmentsAsync(Guid workspaceId, Guid userId, Guid? transactionId, CancellationToken cancellationToken = default)
    {
        await workspaceAuthorizationService.EnsureMemberAsync(workspaceId, userId, cancellationToken);
        var query = dbContext.Attachments.Where(x => x.WorkspaceId == workspaceId);
        if (transactionId.HasValue)
        {
            query = query.Where(x => x.TransactionId == transactionId.Value);
        }

        return await query.OrderByDescending(x => x.CreatedAtUtc)
            .Select(x => new AttachmentResponse(x.Id, x.TransactionId, x.FileName, x.ContentType, x.StorageKey, x.SizeInBytes))
            .ToListAsync(cancellationToken);
    }

    public async Task DeleteAttachmentAsync(Guid workspaceId, Guid userId, Guid attachmentId, CancellationToken cancellationToken = default)
    {
        await workspaceAuthorizationService.EnsureMemberAsync(workspaceId, userId, cancellationToken);
        var attachment = await FindWorkspaceEntityAsync(dbContext.Attachments, workspaceId, attachmentId, cancellationToken);
        dbContext.Attachments.Remove(attachment);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<ImportJobResponse> CreateImportJobAsync(Guid workspaceId, Guid userId, CreateImportJobRequest request, CancellationToken cancellationToken = default)
    {
        await workspaceAuthorizationService.EnsureRoleAsync(workspaceId, userId, WorkspaceRole.Admin, cancellationToken);
        var job = new ImportJob
        {
            WorkspaceId = workspaceId,
            FileName = request.FileName,
            CsvContent = request.CsvContent,
            CreatedByUserId = userId
        };

        dbContext.ImportJobs.Add(job);
        await dbContext.SaveChangesAsync(cancellationToken);
        return MapImportJob(job);
    }

    public async Task<IReadOnlyCollection<ImportJobResponse>> GetImportJobsAsync(Guid workspaceId, Guid userId, CancellationToken cancellationToken = default)
    {
        await workspaceAuthorizationService.EnsureRoleAsync(workspaceId, userId, WorkspaceRole.Admin, cancellationToken);
        return await dbContext.ImportJobs.Where(x => x.WorkspaceId == workspaceId)
            .OrderByDescending(x => x.CreatedAtUtc)
            .Select(x => new ImportJobResponse(x.Id, x.FileName, x.Status, x.ProcessedRows, x.ImportedRows, x.ErrorMessage, x.StartedAtUtc, x.CompletedAtUtc))
            .ToListAsync(cancellationToken);
    }

    public async Task<ImportJobResponse> GetImportJobAsync(Guid workspaceId, Guid userId, Guid importJobId, CancellationToken cancellationToken = default)
    {
        await workspaceAuthorizationService.EnsureRoleAsync(workspaceId, userId, WorkspaceRole.Admin, cancellationToken);
        var job = await FindWorkspaceEntityAsync(dbContext.ImportJobs, workspaceId, importJobId, cancellationToken);
        return MapImportJob(job);
    }

    public async Task<IReadOnlyCollection<ExchangeRateResponse>> GetExchangeRatesAsync(Guid workspaceId, Guid userId, CancellationToken cancellationToken = default)
    {
        await workspaceAuthorizationService.EnsureMemberAsync(workspaceId, userId, cancellationToken);
        return await dbContext.ExchangeRates.Where(x => x.WorkspaceId == workspaceId)
            .OrderByDescending(x => x.EffectiveDate)
            .Select(x => new ExchangeRateResponse(x.Id, x.SourceCurrencyCode, x.TargetCurrencyCode, x.Rate, x.EffectiveDate))
            .ToListAsync(cancellationToken);
    }

    public async Task<ExchangeRateResponse> CreateExchangeRateAsync(Guid workspaceId, Guid userId, CreateExchangeRateRequest request, CancellationToken cancellationToken = default)
    {
        await workspaceAuthorizationService.EnsureRoleAsync(workspaceId, userId, WorkspaceRole.Admin, cancellationToken);
        var exchangeRate = new ExchangeRate
        {
            WorkspaceId = workspaceId,
            SourceCurrencyCode = request.SourceCurrencyCode.ToUpperInvariant(),
            TargetCurrencyCode = request.TargetCurrencyCode.ToUpperInvariant(),
            Rate = request.Rate,
            EffectiveDate = request.EffectiveDate,
            CreatedByUserId = userId
        };

        dbContext.ExchangeRates.Add(exchangeRate);
        await dbContext.SaveChangesAsync(cancellationToken);
        return new ExchangeRateResponse(exchangeRate.Id, exchangeRate.SourceCurrencyCode, exchangeRate.TargetCurrencyCode, exchangeRate.Rate, exchangeRate.EffectiveDate);
    }

    public async Task<DashboardSummaryResponse> GetDashboardSummaryAsync(Guid workspaceId, Guid userId, CancellationToken cancellationToken = default)
    {
        await workspaceAuthorizationService.EnsureMemberAsync(workspaceId, userId, cancellationToken);
        var transactions = await dbContext.Transactions.Where(x => x.WorkspaceId == workspaceId).ToListAsync(cancellationToken);
        var budgets = await dbContext.Budgets.Where(x => x.WorkspaceId == workspaceId && x.IsActive).ToListAsync(cancellationToken);
        var goals = await dbContext.SavingsGoals.Where(x => x.WorkspaceId == workspaceId).ToListAsync(cancellationToken);

        var income = transactions.Where(x => x.Type == TransactionType.Income).Sum(x => x.BaseAmount);
        var expenses = transactions.Where(x => x.Type == TransactionType.Expense).Sum(x => x.BaseAmount);
        var totalBudget = budgets.Sum(x => x.LimitAmount);
        var budgetUsage = totalBudget == 0 ? 0m : Math.Round(expenses / totalBudget * 100m, 2);
        var savingsProgress = goals.Count == 0 ? 0m : Math.Round(goals.Average(x => x.TargetAmount == 0 ? 0m : x.CurrentAmount / x.TargetAmount * 100m), 2);
        return new DashboardSummaryResponse(income, expenses, income - expenses, budgetUsage, savingsProgress);
    }

    public async Task<IReadOnlyCollection<MonthlySummaryItem>> GetMonthlySummaryAsync(Guid workspaceId, Guid userId, CancellationToken cancellationToken = default)
    {
        await workspaceAuthorizationService.EnsureMemberAsync(workspaceId, userId, cancellationToken);
        var transactions = await dbContext.Transactions
            .Where(x => x.WorkspaceId == workspaceId)
            .ToListAsync(cancellationToken);

        return transactions
            .GroupBy(x => new { x.OccurredAtUtc.Year, x.OccurredAtUtc.Month })
            .Select(g => new MonthlySummaryItem(
                g.Key.Year,
                g.Key.Month,
                g.Where(x => x.Type == TransactionType.Income).Sum(x => x.BaseAmount),
                g.Where(x => x.Type == TransactionType.Expense).Sum(x => x.BaseAmount)))
            .OrderBy(x => x.Year)
            .ThenBy(x => x.Month)
            .ToList();
    }

    public async Task<IReadOnlyCollection<CategoryBreakdownItem>> GetCategoryBreakdownAsync(Guid workspaceId, Guid userId, CancellationToken cancellationToken = default)
    {
        await workspaceAuthorizationService.EnsureMemberAsync(workspaceId, userId, cancellationToken);
        var items = await dbContext.Transactions
            .Where(x => x.WorkspaceId == workspaceId && x.CategoryId != null)
            .Join(
                dbContext.Categories,
                transaction => transaction.CategoryId,
                category => category.Id,
                (transaction, category) => new { category.Name, transaction.BaseAmount })
            .ToListAsync(cancellationToken);

        return items
            .GroupBy(x => x.Name)
            .Select(g => new CategoryBreakdownItem(g.Key, g.Sum(x => x.BaseAmount)))
            .OrderByDescending(x => x.TotalAmount)
            .ToList();
    }

    public async Task<IReadOnlyCollection<BudgetActualItem>> GetBudgetActualsAsync(Guid workspaceId, Guid userId, CancellationToken cancellationToken = default)
    {
        await workspaceAuthorizationService.EnsureMemberAsync(workspaceId, userId, cancellationToken);
        var actuals = await GetBudgetActualLookupAsync(workspaceId, cancellationToken);
        return await dbContext.Budgets.Where(x => x.WorkspaceId == workspaceId)
            .Select(x => new BudgetActualItem(x.Id, x.Name, x.LimitAmount, actuals.GetValueOrDefault(x.Id), x.CurrencyCode))
            .ToListAsync(cancellationToken);
    }

    public Task<IReadOnlyCollection<SavingsGoalResponse>> GetSavingsProgressAsync(Guid workspaceId, Guid userId, CancellationToken cancellationToken = default)
        => GetSavingsGoalsAsync(workspaceId, userId, cancellationToken);

    public async Task<IReadOnlyCollection<AccountBalanceItem>> GetAccountBalancesAsync(Guid workspaceId, Guid userId, CancellationToken cancellationToken = default)
    {
        await workspaceAuthorizationService.EnsureMemberAsync(workspaceId, userId, cancellationToken);
        return await dbContext.Accounts.Where(x => x.WorkspaceId == workspaceId)
            .OrderBy(x => x.Name)
            .Select(x => new AccountBalanceItem(x.Id, x.Name, x.CurrentBalance, x.CurrencyCode))
            .ToListAsync(cancellationToken);
    }

    private static RecurringTransactionResponse MapRecurringTransaction(RecurringTransaction recurring)
        => new(recurring.Id, recurring.Title, recurring.AccountId, recurring.CategoryId, recurring.TransferAccountId, recurring.Type, recurring.Amount, recurring.CurrencyCode, recurring.BaseAmount, recurring.BaseCurrencyCode, recurring.Interval, recurring.NextOccurrenceUtc, recurring.LastGeneratedAtUtc, recurring.IsActive);

    private static ImportJobResponse MapImportJob(ImportJob job)
        => new(job.Id, job.FileName, job.Status, job.ProcessedRows, job.ImportedRows, job.ErrorMessage, job.StartedAtUtc, job.CompletedAtUtc);

    private static AccountResponse MapAccount(Account account)
        => new(account.Id, account.Name, account.CurrencyCode, account.Type, account.OpeningBalance, account.CurrentBalance, account.IsArchived);
}
