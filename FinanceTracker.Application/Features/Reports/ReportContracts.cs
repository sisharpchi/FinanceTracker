namespace FinanceTracker.Application.Features.Reports;

public sealed record DashboardSummaryResponse(decimal TotalIncome, decimal TotalExpenses, decimal NetAmount, decimal BudgetUsage, decimal SavingsProgress);
public sealed record CategoryBreakdownItem(string CategoryName, decimal TotalAmount);
public sealed record MonthlySummaryItem(int Year, int Month, decimal Income, decimal Expenses);
public sealed record AccountBalanceItem(Guid AccountId, string AccountName, decimal CurrentBalance, string CurrencyCode);
public sealed record BudgetActualItem(Guid BudgetId, string BudgetName, decimal LimitAmount, decimal ActualAmount, string CurrencyCode);
