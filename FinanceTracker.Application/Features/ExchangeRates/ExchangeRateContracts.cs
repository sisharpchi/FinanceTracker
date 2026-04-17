namespace FinanceTracker.Application.Features.ExchangeRates;

public sealed record CreateExchangeRateRequest(string SourceCurrencyCode, string TargetCurrencyCode, decimal Rate, DateOnly EffectiveDate);
public sealed record ExchangeRateResponse(Guid Id, string SourceCurrencyCode, string TargetCurrencyCode, decimal Rate, DateOnly EffectiveDate);
