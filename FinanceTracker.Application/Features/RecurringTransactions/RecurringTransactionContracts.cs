using FinanceTracker.Domain.Enums;

namespace FinanceTracker.Application.Features.RecurringTransactions;

public sealed record CreateRecurringTransactionRequest(string Title, Guid AccountId, Guid? CategoryId, Guid? TransferAccountId, TransactionType Type, decimal Amount, string CurrencyCode, RecurringInterval Interval, DateTime NextOccurrenceUtc);
public sealed record UpdateRecurringTransactionRequest(string Title, Guid AccountId, Guid? CategoryId, Guid? TransferAccountId, TransactionType Type, decimal Amount, string CurrencyCode, RecurringInterval Interval, DateTime NextOccurrenceUtc, bool IsActive);
public sealed record RecurringTransactionResponse(Guid Id, string Title, Guid AccountId, Guid? CategoryId, Guid? TransferAccountId, TransactionType Type, decimal Amount, string CurrencyCode, decimal BaseAmount, string BaseCurrencyCode, RecurringInterval Interval, DateTime NextOccurrenceUtc, DateTime? LastGeneratedAtUtc, bool IsActive);
