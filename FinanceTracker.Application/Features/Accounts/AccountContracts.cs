using FinanceTracker.Domain.Enums;

namespace FinanceTracker.Application.Features.Accounts;

public sealed record CreateAccountRequest(string Name, string CurrencyCode, AccountType Type, decimal OpeningBalance);
public sealed record UpdateAccountRequest(string Name, string CurrencyCode, AccountType Type, decimal OpeningBalance, bool IsArchived);
public sealed record AccountResponse(Guid Id, string Name, string CurrencyCode, AccountType Type, decimal OpeningBalance, decimal CurrentBalance, bool IsArchived);
