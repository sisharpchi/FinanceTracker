using FinanceTracker.Application.Abstractions.Services;
using FinanceTracker.Application.Features.ExchangeRates;
using Microsoft.AspNetCore.Mvc;

namespace FinanceTracker.Api.Controllers;

[Route("api/v1/exchange-rates")]
public sealed class ExchangeRatesController(ICurrentUserService currentUserService, IFinanceTrackerService financeTrackerService)
    : BaseWorkspaceController(currentUserService)
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyCollection<ExchangeRateResponse>>> Get(CancellationToken cancellationToken)
        => Ok(await financeTrackerService.GetExchangeRatesAsync(WorkspaceId, UserId, cancellationToken));

    [HttpPost]
    public async Task<ActionResult<ExchangeRateResponse>> Create(CreateExchangeRateRequest request, CancellationToken cancellationToken)
        => Ok(await financeTrackerService.CreateExchangeRateAsync(WorkspaceId, UserId, request, cancellationToken));
}
