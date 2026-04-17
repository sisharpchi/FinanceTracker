using FinanceTracker.Application.Abstractions.Services;
using FinanceTracker.Application.Features.Budgets;
using Microsoft.AspNetCore.Mvc;

namespace FinanceTracker.Api.Controllers;

[Route("api/v1/budgets")]
public sealed class BudgetsController(ICurrentUserService currentUserService, IFinanceTrackerService financeTrackerService)
    : BaseWorkspaceController(currentUserService)
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyCollection<BudgetResponse>>> Get(CancellationToken cancellationToken)
        => Ok(await financeTrackerService.GetBudgetsAsync(WorkspaceId, UserId, cancellationToken));

    [HttpPost]
    public async Task<ActionResult<BudgetResponse>> Create(CreateBudgetRequest request, CancellationToken cancellationToken)
        => Ok(await financeTrackerService.CreateBudgetAsync(WorkspaceId, UserId, request, cancellationToken));

    [HttpPut("{budgetId:guid}")]
    public async Task<ActionResult<BudgetResponse>> Update(Guid budgetId, UpdateBudgetRequest request, CancellationToken cancellationToken)
        => Ok(await financeTrackerService.UpdateBudgetAsync(WorkspaceId, UserId, budgetId, request, cancellationToken));

    [HttpDelete("{budgetId:guid}")]
    public async Task<IActionResult> Delete(Guid budgetId, CancellationToken cancellationToken)
    {
        await financeTrackerService.DeleteBudgetAsync(WorkspaceId, UserId, budgetId, cancellationToken);
        return NoContent();
    }
}
