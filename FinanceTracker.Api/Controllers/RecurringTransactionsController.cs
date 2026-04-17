using FinanceTracker.Application.Abstractions.Services;
using FinanceTracker.Application.Features.RecurringTransactions;
using Microsoft.AspNetCore.Mvc;

namespace FinanceTracker.Api.Controllers;

[Route("api/v1/recurring-transactions")]
public sealed class RecurringTransactionsController(ICurrentUserService currentUserService, IFinanceTrackerService financeTrackerService)
    : BaseWorkspaceController(currentUserService)
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyCollection<RecurringTransactionResponse>>> Get(CancellationToken cancellationToken)
        => Ok(await financeTrackerService.GetRecurringTransactionsAsync(WorkspaceId, UserId, cancellationToken));

    [HttpPost]
    public async Task<ActionResult<RecurringTransactionResponse>> Create(CreateRecurringTransactionRequest request, CancellationToken cancellationToken)
        => Ok(await financeTrackerService.CreateRecurringTransactionAsync(WorkspaceId, UserId, request, cancellationToken));

    [HttpPut("{recurringTransactionId:guid}")]
    public async Task<ActionResult<RecurringTransactionResponse>> Update(Guid recurringTransactionId, UpdateRecurringTransactionRequest request, CancellationToken cancellationToken)
        => Ok(await financeTrackerService.UpdateRecurringTransactionAsync(WorkspaceId, UserId, recurringTransactionId, request, cancellationToken));

    [HttpDelete("{recurringTransactionId:guid}")]
    public async Task<IActionResult> Delete(Guid recurringTransactionId, CancellationToken cancellationToken)
    {
        await financeTrackerService.DeleteRecurringTransactionAsync(WorkspaceId, UserId, recurringTransactionId, cancellationToken);
        return NoContent();
    }
}
