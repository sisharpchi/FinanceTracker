using FinanceTracker.Application.Abstractions.Services;
using FinanceTracker.Application.Features.Accounts;
using Microsoft.AspNetCore.Mvc;

namespace FinanceTracker.Api.Controllers;

[Route("api/v1/accounts")]
public sealed class AccountsController(ICurrentUserService currentUserService, IFinanceTrackerService financeTrackerService)
    : BaseWorkspaceController(currentUserService)
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyCollection<AccountResponse>>> Get(CancellationToken cancellationToken)
        => Ok(await financeTrackerService.GetAccountsAsync(WorkspaceId, UserId, cancellationToken));

    [HttpPost]
    public async Task<ActionResult<AccountResponse>> Create(CreateAccountRequest request, CancellationToken cancellationToken)
        => Ok(await financeTrackerService.CreateAccountAsync(WorkspaceId, UserId, request, cancellationToken));

    [HttpPut("{accountId:guid}")]
    public async Task<ActionResult<AccountResponse>> Update(Guid accountId, UpdateAccountRequest request, CancellationToken cancellationToken)
        => Ok(await financeTrackerService.UpdateAccountAsync(WorkspaceId, UserId, accountId, request, cancellationToken));

    [HttpDelete("{accountId:guid}")]
    public async Task<IActionResult> Delete(Guid accountId, CancellationToken cancellationToken)
    {
        await financeTrackerService.DeleteAccountAsync(WorkspaceId, UserId, accountId, cancellationToken);
        return NoContent();
    }
}
