using FinanceTracker.Domain.Enums;

namespace FinanceTracker.Application.Features.Budgets;

public sealed record CreateBudgetRequest(string Name, Guid? CategoryId, BudgetInterval Interval, decimal LimitAmount, string CurrencyCode, DateOnly StartDate);
public sealed record UpdateBudgetRequest(string Name, Guid? CategoryId, BudgetInterval Interval, decimal LimitAmount, string CurrencyCode, DateOnly StartDate, bool IsActive);
public sealed record BudgetResponse(Guid Id, string Name, Guid? CategoryId, BudgetInterval Interval, decimal LimitAmount, string CurrencyCode, DateOnly StartDate, bool IsActive, decimal ActualAmount);
