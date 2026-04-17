using FinanceTracker.Application.Abstractions.Services;
using FinanceTracker.Application.Common;
using FinanceTracker.Application.Features.Transactions;
using FinanceTracker.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace FinanceTracker.Api.Controllers;

[Route("api/v1/transactions")]
public sealed class TransactionsController(ICurrentUserService currentUserService, IFinanceTrackerService financeTrackerService)
    : BaseWorkspaceController(currentUserService)
{
    [HttpGet]
    public async Task<ActionResult<PagedResult<TransactionResponse>>> Get(
        [FromQuery] Guid? accountId,
        [FromQuery] Guid? categoryId,
        [FromQuery] DateTime? fromUtc,
        [FromQuery] DateTime? toUtc,
        [FromQuery] TransactionType? type,
        [FromQuery] int page,
        [FromQuery] int pageSize,
        CancellationToken cancellationToken)
        => Ok(await financeTrackerService.GetTransactionsAsync(WorkspaceId, UserId, new TransactionFilter(accountId, categoryId, fromUtc, toUtc, type, page == 0 ? 1 : page, pageSize == 0 ? 50 : pageSize), cancellationToken));

    [HttpGet("{transactionId:guid}")]
    public async Task<ActionResult<TransactionResponse>> GetById(Guid transactionId, CancellationToken cancellationToken)
        => Ok(await financeTrackerService.GetTransactionAsync(WorkspaceId, UserId, transactionId, cancellationToken));

    [HttpPost]
    public async Task<ActionResult<TransactionResponse>> Create(CreateTransactionRequest request, CancellationToken cancellationToken)
        => Ok(await financeTrackerService.CreateTransactionAsync(WorkspaceId, UserId, request, cancellationToken));

    [HttpPut("{transactionId:guid}")]
    public async Task<ActionResult<TransactionResponse>> Update(Guid transactionId, UpdateTransactionRequest request, CancellationToken cancellationToken)
        => Ok(await financeTrackerService.UpdateTransactionAsync(WorkspaceId, UserId, transactionId, request, cancellationToken));

    [HttpDelete("{transactionId:guid}")]
    public async Task<IActionResult> Delete(Guid transactionId, CancellationToken cancellationToken)
    {
        await financeTrackerService.DeleteTransactionAsync(WorkspaceId, UserId, transactionId, cancellationToken);
        return NoContent();
    }
}
