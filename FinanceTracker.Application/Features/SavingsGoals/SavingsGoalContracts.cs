namespace FinanceTracker.Application.Features.SavingsGoals;

public sealed record CreateSavingsGoalRequest(string Name, decimal TargetAmount, decimal CurrentAmount, string CurrencyCode, DateOnly? TargetDate);
public sealed record UpdateSavingsGoalRequest(string Name, decimal TargetAmount, decimal CurrentAmount, string CurrencyCode, DateOnly? TargetDate, bool IsCompleted);
public sealed record SavingsGoalResponse(Guid Id, string Name, decimal TargetAmount, decimal CurrentAmount, string CurrencyCode, DateOnly? TargetDate, bool IsCompleted, decimal ProgressPercentage);
