using FinanceTracker.Application.Common;
using FinanceTracker.Application.Features.Budgets;
using FinanceTracker.Application.Features.Categories;
using FinanceTracker.Application.Features.SavingsGoals;
using FinanceTracker.Application.Features.Transactions;
using FinanceTracker.Domain.Common;
using FinanceTracker.Domain.Entities;
using FinanceTracker.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace FinanceTracker.Infrastructure;

public sealed partial class FinanceTrackerService
{
    public async Task<IReadOnlyCollection<CategoryResponse>> GetCategoriesAsync(Guid workspaceId, Guid userId, CancellationToken cancellationToken = default)
    {
        await workspaceAuthorizationService.EnsureMemberAsync(workspaceId, userId, cancellationToken);
        return await dbContext.Categories.Where(x => x.WorkspaceId == workspaceId)
            .OrderBy(x => x.Name)
            .Select(x => new CategoryResponse(x.Id, x.Name, x.Type, x.ColorHex, x.IsArchived))
            .ToListAsync(cancellationToken);
    }

    public async Task<CategoryResponse> CreateCategoryAsync(Guid workspaceId, Guid userId, CreateCategoryRequest request, CancellationToken cancellationToken = default)
    {
        await workspaceAuthorizationService.EnsureMemberAsync(workspaceId, userId, cancellationToken);
        var category = new Category
        {
            WorkspaceId = workspaceId,
            Name = request.Name,
            Type = request.Type,
            ColorHex = request.ColorHex,
            CreatedByUserId = userId
        };

        dbContext.Categories.Add(category);
        await dbContext.SaveChangesAsync(cancellationToken);
        return new CategoryResponse(category.Id, category.Name, category.Type, category.ColorHex, category.IsArchived);
    }

    public async Task<CategoryResponse> UpdateCategoryAsync(Guid workspaceId, Guid userId, Guid categoryId, UpdateCategoryRequest request, CancellationToken cancellationToken = default)
    {
        await workspaceAuthorizationService.EnsureMemberAsync(workspaceId, userId, cancellationToken);
        var category = await FindWorkspaceEntityAsync(dbContext.Categories, workspaceId, categoryId, cancellationToken);
        category.Name = request.Name;
        category.Type = request.Type;
        category.ColorHex = request.ColorHex;
        category.IsArchived = request.IsArchived;
        category.UpdatedAtUtc = DateTime.UtcNow;
        await dbContext.SaveChangesAsync(cancellationToken);
        return new CategoryResponse(category.Id, category.Name, category.Type, category.ColorHex, category.IsArchived);
    }

    public async Task DeleteCategoryAsync(Guid workspaceId, Guid userId, Guid categoryId, CancellationToken cancellationToken = default)
    {
        await workspaceAuthorizationService.EnsureMemberAsync(workspaceId, userId, cancellationToken);
        var category = await FindWorkspaceEntityAsync(dbContext.Categories, workspaceId, categoryId, cancellationToken);
        dbContext.Categories.Remove(category);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<PagedResult<TransactionResponse>> GetTransactionsAsync(Guid workspaceId, Guid userId, TransactionFilter filter, CancellationToken cancellationToken = default)
    {
        await workspaceAuthorizationService.EnsureMemberAsync(workspaceId, userId, cancellationToken);
        var query = dbContext.Transactions.Where(x => x.WorkspaceId == workspaceId);

        if (filter.AccountId.HasValue) query = query.Where(x => x.AccountId == filter.AccountId.Value);
        if (filter.CategoryId.HasValue) query = query.Where(x => x.CategoryId == filter.CategoryId.Value);
        if (filter.FromUtc.HasValue) query = query.Where(x => x.OccurredAtUtc >= filter.FromUtc.Value);
        if (filter.ToUtc.HasValue) query = query.Where(x => x.OccurredAtUtc <= filter.ToUtc.Value);
        if (filter.Type.HasValue) query = query.Where(x => x.Type == filter.Type.Value);

        var total = await query.CountAsync(cancellationToken);
        var items = await query.OrderByDescending(x => x.OccurredAtUtc)
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .Select(x => new TransactionResponse(x.Id, x.AccountId, x.CategoryId, x.TransferAccountId, x.Type, x.Amount, x.CurrencyCode, x.BaseAmount, x.BaseCurrencyCode, x.AppliedRate, x.OccurredAtUtc, x.Description, x.Tags))
            .ToListAsync(cancellationToken);

        return new PagedResult<TransactionResponse>(items, filter.Page, filter.PageSize, total);
    }

    public async Task<TransactionResponse> GetTransactionAsync(Guid workspaceId, Guid userId, Guid transactionId, CancellationToken cancellationToken = default)
    {
        await workspaceAuthorizationService.EnsureMemberAsync(workspaceId, userId, cancellationToken);
        var transaction = await FindWorkspaceEntityAsync(dbContext.Transactions, workspaceId, transactionId, cancellationToken);
        return MapTransaction(transaction);
    }

    public async Task<TransactionResponse> CreateTransactionAsync(Guid workspaceId, Guid userId, CreateTransactionRequest request, CancellationToken cancellationToken = default)
    {
        await workspaceAuthorizationService.EnsureMemberAsync(workspaceId, userId, cancellationToken);
        var workspace = await dbContext.Workspaces.FirstAsync(x => x.Id == workspaceId, cancellationToken);
        var rate = await ResolveExchangeRateAsync(workspaceId, request.CurrencyCode, workspace.BaseCurrencyCode, request.ExchangeRateId, request.OccurredAtUtc, cancellationToken);
        var transaction = new Transaction
        {
            WorkspaceId = workspaceId,
            AccountId = request.AccountId,
            CategoryId = request.CategoryId,
            TransferAccountId = request.TransferAccountId,
            ExchangeRateId = request.ExchangeRateId,
            Type = request.Type,
            Amount = request.Amount,
            CurrencyCode = request.CurrencyCode.ToUpperInvariant(),
            BaseAmount = decimal.Round(request.Amount * rate, 2, MidpointRounding.AwayFromZero),
            BaseCurrencyCode = workspace.BaseCurrencyCode,
            AppliedRate = rate,
            OccurredAtUtc = request.OccurredAtUtc,
            Description = request.Description,
            Tags = request.Tags,
            CreatedByUserId = userId,
            Splits = request.Splits?.Select(x => new TransactionSplit
            {
                CategoryId = x.CategoryId,
                Amount = x.Amount,
                BaseAmount = x.BaseAmount,
                Notes = x.Notes,
                CreatedByUserId = userId
            }).ToList() ?? []
        };

        dbContext.Transactions.Add(transaction);
        await ApplyAccountBalanceDeltaAsync(request.AccountId, request.Type, request.Amount, cancellationToken);
        if (request.Type == TransactionType.Transfer && request.TransferAccountId.HasValue)
        {
            await ApplyTransferBalanceDeltaAsync(request.TransferAccountId.Value, request.Amount, cancellationToken);
        }

        await dbContext.SaveChangesAsync(cancellationToken);
        return MapTransaction(transaction);
    }

    public async Task<TransactionResponse> UpdateTransactionAsync(Guid workspaceId, Guid userId, Guid transactionId, UpdateTransactionRequest request, CancellationToken cancellationToken = default)
    {
        await workspaceAuthorizationService.EnsureMemberAsync(workspaceId, userId, cancellationToken);
        var workspace = await dbContext.Workspaces.FirstAsync(x => x.Id == workspaceId, cancellationToken);
        var transaction = await dbContext.Transactions.Include(x => x.Splits).FirstAsync(x => x.Id == transactionId && x.WorkspaceId == workspaceId, cancellationToken);

        await ApplyAccountBalanceDeltaAsync(transaction.AccountId, Invert(transaction.Type), transaction.Amount, cancellationToken);
        if (transaction.Type == TransactionType.Transfer && transaction.TransferAccountId.HasValue)
        {
            await ApplyTransferBalanceDeltaAsync(transaction.TransferAccountId.Value, -transaction.Amount, cancellationToken);
        }

        var rate = await ResolveExchangeRateAsync(workspaceId, request.CurrencyCode, workspace.BaseCurrencyCode, request.ExchangeRateId, request.OccurredAtUtc, cancellationToken);
        transaction.AccountId = request.AccountId;
        transaction.CategoryId = request.CategoryId;
        transaction.TransferAccountId = request.TransferAccountId;
        transaction.ExchangeRateId = request.ExchangeRateId;
        transaction.Type = request.Type;
        transaction.Amount = request.Amount;
        transaction.CurrencyCode = request.CurrencyCode.ToUpperInvariant();
        transaction.BaseAmount = decimal.Round(request.Amount * rate, 2, MidpointRounding.AwayFromZero);
        transaction.BaseCurrencyCode = workspace.BaseCurrencyCode;
        transaction.AppliedRate = rate;
        transaction.OccurredAtUtc = request.OccurredAtUtc;
        transaction.Description = request.Description;
        transaction.Tags = request.Tags;
        transaction.UpdatedAtUtc = DateTime.UtcNow;

        dbContext.TransactionSplits.RemoveRange(transaction.Splits);
        transaction.Splits = request.Splits?.Select(x => new TransactionSplit
        {
            TransactionId = transaction.Id,
            CategoryId = x.CategoryId,
            Amount = x.Amount,
            BaseAmount = x.BaseAmount,
            Notes = x.Notes,
            CreatedByUserId = userId
        }).ToList() ?? [];

        await ApplyAccountBalanceDeltaAsync(request.AccountId, request.Type, request.Amount, cancellationToken);
        if (request.Type == TransactionType.Transfer && request.TransferAccountId.HasValue)
        {
            await ApplyTransferBalanceDeltaAsync(request.TransferAccountId.Value, request.Amount, cancellationToken);
        }

        await dbContext.SaveChangesAsync(cancellationToken);
        return MapTransaction(transaction);
    }

    public async Task DeleteTransactionAsync(Guid workspaceId, Guid userId, Guid transactionId, CancellationToken cancellationToken = default)
    {
        await workspaceAuthorizationService.EnsureMemberAsync(workspaceId, userId, cancellationToken);
        var transaction = await dbContext.Transactions.Include(x => x.Splits).FirstAsync(x => x.Id == transactionId && x.WorkspaceId == workspaceId, cancellationToken);
        await ApplyAccountBalanceDeltaAsync(transaction.AccountId, Invert(transaction.Type), transaction.Amount, cancellationToken);
        if (transaction.Type == TransactionType.Transfer && transaction.TransferAccountId.HasValue)
        {
            await ApplyTransferBalanceDeltaAsync(transaction.TransferAccountId.Value, -transaction.Amount, cancellationToken);
        }

        dbContext.Transactions.Remove(transaction);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyCollection<BudgetResponse>> GetBudgetsAsync(Guid workspaceId, Guid userId, CancellationToken cancellationToken = default)
    {
        await workspaceAuthorizationService.EnsureMemberAsync(workspaceId, userId, cancellationToken);
        var actuals = await GetBudgetActualLookupAsync(workspaceId, cancellationToken);
        return await dbContext.Budgets.Where(x => x.WorkspaceId == workspaceId)
            .OrderBy(x => x.Name)
            .Select(x => new BudgetResponse(x.Id, x.Name, x.CategoryId, x.Interval, x.LimitAmount, x.CurrencyCode, x.StartDate, x.IsActive, actuals.GetValueOrDefault(x.Id)))
            .ToListAsync(cancellationToken);
    }

    public async Task<BudgetResponse> CreateBudgetAsync(Guid workspaceId, Guid userId, CreateBudgetRequest request, CancellationToken cancellationToken = default)
    {
        await workspaceAuthorizationService.EnsureMemberAsync(workspaceId, userId, cancellationToken);
        var budget = new Budget
        {
            WorkspaceId = workspaceId,
            Name = request.Name,
            CategoryId = request.CategoryId,
            Interval = request.Interval,
            LimitAmount = request.LimitAmount,
            CurrencyCode = request.CurrencyCode.ToUpperInvariant(),
            StartDate = request.StartDate,
            CreatedByUserId = userId
        };

        dbContext.Budgets.Add(budget);
        await dbContext.SaveChangesAsync(cancellationToken);
        return new BudgetResponse(budget.Id, budget.Name, budget.CategoryId, budget.Interval, budget.LimitAmount, budget.CurrencyCode, budget.StartDate, budget.IsActive, 0m);
    }

    public async Task<BudgetResponse> UpdateBudgetAsync(Guid workspaceId, Guid userId, Guid budgetId, UpdateBudgetRequest request, CancellationToken cancellationToken = default)
    {
        await workspaceAuthorizationService.EnsureMemberAsync(workspaceId, userId, cancellationToken);
        var budget = await FindWorkspaceEntityAsync(dbContext.Budgets, workspaceId, budgetId, cancellationToken);
        budget.Name = request.Name;
        budget.CategoryId = request.CategoryId;
        budget.Interval = request.Interval;
        budget.LimitAmount = request.LimitAmount;
        budget.CurrencyCode = request.CurrencyCode.ToUpperInvariant();
        budget.StartDate = request.StartDate;
        budget.IsActive = request.IsActive;
        budget.UpdatedAtUtc = DateTime.UtcNow;
        await dbContext.SaveChangesAsync(cancellationToken);
        var actuals = await GetBudgetActualLookupAsync(workspaceId, cancellationToken);
        return new BudgetResponse(budget.Id, budget.Name, budget.CategoryId, budget.Interval, budget.LimitAmount, budget.CurrencyCode, budget.StartDate, budget.IsActive, actuals.GetValueOrDefault(budget.Id));
    }

    public async Task DeleteBudgetAsync(Guid workspaceId, Guid userId, Guid budgetId, CancellationToken cancellationToken = default)
    {
        await workspaceAuthorizationService.EnsureMemberAsync(workspaceId, userId, cancellationToken);
        var budget = await FindWorkspaceEntityAsync(dbContext.Budgets, workspaceId, budgetId, cancellationToken);
        dbContext.Budgets.Remove(budget);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyCollection<SavingsGoalResponse>> GetSavingsGoalsAsync(Guid workspaceId, Guid userId, CancellationToken cancellationToken = default)
    {
        await workspaceAuthorizationService.EnsureMemberAsync(workspaceId, userId, cancellationToken);
        return await dbContext.SavingsGoals.Where(x => x.WorkspaceId == workspaceId)
            .OrderBy(x => x.Name)
            .Select(x => new SavingsGoalResponse(x.Id, x.Name, x.TargetAmount, x.CurrentAmount, x.CurrencyCode, x.TargetDate, x.IsCompleted, x.TargetAmount == 0 ? 0 : Math.Round(x.CurrentAmount / x.TargetAmount * 100m, 2)))
            .ToListAsync(cancellationToken);
    }

    public async Task<SavingsGoalResponse> CreateSavingsGoalAsync(Guid workspaceId, Guid userId, CreateSavingsGoalRequest request, CancellationToken cancellationToken = default)
    {
        await workspaceAuthorizationService.EnsureMemberAsync(workspaceId, userId, cancellationToken);
        var goal = new SavingsGoal
        {
            WorkspaceId = workspaceId,
            Name = request.Name,
            TargetAmount = request.TargetAmount,
            CurrentAmount = request.CurrentAmount,
            CurrencyCode = request.CurrencyCode.ToUpperInvariant(),
            TargetDate = request.TargetDate,
            CreatedByUserId = userId
        };

        dbContext.SavingsGoals.Add(goal);
        await dbContext.SaveChangesAsync(cancellationToken);
        return MapSavingsGoal(goal);
    }

    public async Task<SavingsGoalResponse> UpdateSavingsGoalAsync(Guid workspaceId, Guid userId, Guid goalId, UpdateSavingsGoalRequest request, CancellationToken cancellationToken = default)
    {
        await workspaceAuthorizationService.EnsureMemberAsync(workspaceId, userId, cancellationToken);
        var goal = await FindWorkspaceEntityAsync(dbContext.SavingsGoals, workspaceId, goalId, cancellationToken);
        goal.Name = request.Name;
        goal.TargetAmount = request.TargetAmount;
        goal.CurrentAmount = request.CurrentAmount;
        goal.CurrencyCode = request.CurrencyCode.ToUpperInvariant();
        goal.TargetDate = request.TargetDate;
        goal.IsCompleted = request.IsCompleted;
        goal.UpdatedAtUtc = DateTime.UtcNow;
        await dbContext.SaveChangesAsync(cancellationToken);
        return MapSavingsGoal(goal);
    }

    public async Task DeleteSavingsGoalAsync(Guid workspaceId, Guid userId, Guid goalId, CancellationToken cancellationToken = default)
    {
        await workspaceAuthorizationService.EnsureMemberAsync(workspaceId, userId, cancellationToken);
        var goal = await FindWorkspaceEntityAsync(dbContext.SavingsGoals, workspaceId, goalId, cancellationToken);
        dbContext.SavingsGoals.Remove(goal);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    private async Task<T> FindWorkspaceEntityAsync<T>(DbSet<T> dbSet, Guid workspaceId, Guid id, CancellationToken cancellationToken)
        where T : WorkspaceEntity
    {
        return await dbSet.FirstOrDefaultAsync(x => x.Id == id && x.WorkspaceId == workspaceId, cancellationToken)
            ?? throw new KeyNotFoundException($"{typeof(T).Name} '{id}' was not found.");
    }

    private async Task<decimal> ResolveExchangeRateAsync(Guid workspaceId, string sourceCurrency, string targetCurrency, Guid? exchangeRateId, DateTime occurredAtUtc, CancellationToken cancellationToken)
    {
        sourceCurrency = sourceCurrency.ToUpperInvariant();
        targetCurrency = targetCurrency.ToUpperInvariant();
        if (sourceCurrency == targetCurrency)
        {
            return 1m;
        }

        if (exchangeRateId.HasValue)
        {
            var rateById = await dbContext.ExchangeRates.FirstOrDefaultAsync(x => x.Id == exchangeRateId.Value && x.WorkspaceId == workspaceId, cancellationToken);
            if (rateById is not null)
            {
                return rateById.Rate;
            }
        }

        var rate = await dbContext.ExchangeRates
            .Where(x => x.WorkspaceId == workspaceId &&
                        x.SourceCurrencyCode == sourceCurrency &&
                        x.TargetCurrencyCode == targetCurrency &&
                        x.EffectiveDate <= DateOnly.FromDateTime(occurredAtUtc))
            .OrderByDescending(x => x.EffectiveDate)
            .FirstOrDefaultAsync(cancellationToken);

        return rate?.Rate ?? 1m;
    }

    private async Task ApplyAccountBalanceDeltaAsync(Guid accountId, TransactionType transactionType, decimal amount, CancellationToken cancellationToken)
    {
        var account = await dbContext.Accounts.FirstAsync(x => x.Id == accountId, cancellationToken);
        account.CurrentBalance += transactionType switch
        {
            TransactionType.Income => amount,
            TransactionType.Expense => -amount,
            TransactionType.Adjustment => amount,
            TransactionType.Transfer => -amount,
            _ => 0m
        };
    }

    private async Task ApplyTransferBalanceDeltaAsync(Guid accountId, decimal amount, CancellationToken cancellationToken)
    {
        var account = await dbContext.Accounts.FirstAsync(x => x.Id == accountId, cancellationToken);
        account.CurrentBalance += amount;
    }

    private async Task<Dictionary<Guid, decimal>> GetBudgetActualLookupAsync(Guid workspaceId, CancellationToken cancellationToken)
    {
        var budgets = await dbContext.Budgets.Where(x => x.WorkspaceId == workspaceId).ToListAsync(cancellationToken);
        var transactions = await dbContext.Transactions.Where(x => x.WorkspaceId == workspaceId && x.Type == TransactionType.Expense).ToListAsync(cancellationToken);

        return budgets.ToDictionary(
            x => x.Id,
            x => transactions.Where(t => x.CategoryId == null || t.CategoryId == x.CategoryId).Sum(t => t.BaseAmount));
    }

    private static CategoryResponse MapCategory(Category category)
        => new(category.Id, category.Name, category.Type, category.ColorHex, category.IsArchived);

    private static TransactionResponse MapTransaction(Transaction transaction)
        => new(transaction.Id, transaction.AccountId, transaction.CategoryId, transaction.TransferAccountId, transaction.Type, transaction.Amount, transaction.CurrencyCode, transaction.BaseAmount, transaction.BaseCurrencyCode, transaction.AppliedRate, transaction.OccurredAtUtc, transaction.Description, transaction.Tags);

    private static SavingsGoalResponse MapSavingsGoal(SavingsGoal goal)
        => new(goal.Id, goal.Name, goal.TargetAmount, goal.CurrentAmount, goal.CurrencyCode, goal.TargetDate, goal.IsCompleted, goal.TargetAmount == 0 ? 0 : Math.Round(goal.CurrentAmount / goal.TargetAmount * 100m, 2));

    private static TransactionType Invert(TransactionType transactionType)
        => transactionType switch
        {
            TransactionType.Income => TransactionType.Expense,
            TransactionType.Expense => TransactionType.Income,
            TransactionType.Transfer => TransactionType.Adjustment,
            TransactionType.Adjustment => TransactionType.Adjustment,
            _ => transactionType
        };
}
