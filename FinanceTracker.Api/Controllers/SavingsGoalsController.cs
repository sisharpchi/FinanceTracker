using FinanceTracker.Application.Abstractions.Services;
using FinanceTracker.Application.Features.SavingsGoals;
using Microsoft.AspNetCore.Mvc;

namespace FinanceTracker.Api.Controllers;

[Route("api/v1/savings-goals")]
public sealed class SavingsGoalsController(ICurrentUserService currentUserService, IFinanceTrackerService financeTrackerService)
    : BaseWorkspaceController(currentUserService)
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyCollection<SavingsGoalResponse>>> Get(CancellationToken cancellationToken)
        => Ok(await financeTrackerService.GetSavingsGoalsAsync(WorkspaceId, UserId, cancellationToken));

    [HttpPost]
    public async Task<ActionResult<SavingsGoalResponse>> Create(CreateSavingsGoalRequest request, CancellationToken cancellationToken)
        => Ok(await financeTrackerService.CreateSavingsGoalAsync(WorkspaceId, UserId, request, cancellationToken));

    [HttpPut("{goalId:guid}")]
    public async Task<ActionResult<SavingsGoalResponse>> Update(Guid goalId, UpdateSavingsGoalRequest request, CancellationToken cancellationToken)
        => Ok(await financeTrackerService.UpdateSavingsGoalAsync(WorkspaceId, UserId, goalId, request, cancellationToken));

    [HttpDelete("{goalId:guid}")]
    public async Task<IActionResult> Delete(Guid goalId, CancellationToken cancellationToken)
    {
        await financeTrackerService.DeleteSavingsGoalAsync(WorkspaceId, UserId, goalId, cancellationToken);
        return NoContent();
    }
}
