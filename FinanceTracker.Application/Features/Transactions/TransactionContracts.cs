using FinanceTracker.Domain.Enums;

namespace FinanceTracker.Application.Features.Transactions;

public sealed record TransactionSplitRequest(Guid? CategoryId, decimal Amount, decimal BaseAmount, string Notes);
public sealed record CreateTransactionRequest(
    Guid AccountId,
    Guid? CategoryId,
    Guid? TransferAccountId,
    Guid? ExchangeRateId,
    TransactionType Type,
    decimal Amount,
    string CurrencyCode,
    DateTime OccurredAtUtc,
    string Description,
    string? Tags,
    IReadOnlyCollection<TransactionSplitRequest>? Splits);
public sealed record UpdateTransactionRequest(
    Guid AccountId,
    Guid? CategoryId,
    Guid? TransferAccountId,
    Guid? ExchangeRateId,
    TransactionType Type,
    decimal Amount,
    string CurrencyCode,
    DateTime OccurredAtUtc,
    string Description,
    string? Tags,
    IReadOnlyCollection<TransactionSplitRequest>? Splits);
public sealed record TransactionFilter(Guid? AccountId, Guid? CategoryId, DateTime? FromUtc, DateTime? ToUtc, TransactionType? Type, int Page = 1, int PageSize = 50);
public sealed record TransactionResponse(Guid Id, Guid AccountId, Guid? CategoryId, Guid? TransferAccountId, TransactionType Type, decimal Amount, string CurrencyCode, decimal BaseAmount, string BaseCurrencyCode, decimal AppliedRate, DateTime OccurredAtUtc, string Description, string? Tags);
