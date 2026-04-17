using FinanceTracker.Application.Abstractions.Services;
using FinanceTracker.Application.Features.Reports;
using Microsoft.AspNetCore.Mvc;

namespace FinanceTracker.Api.Controllers;

[Route("api/v1/reports")]
public sealed class ReportsController(ICurrentUserService currentUserService, IFinanceTrackerService financeTrackerService)
    : BaseWorkspaceController(currentUserService)
{
    [HttpGet("dashboard")]
    public async Task<ActionResult<DashboardSummaryResponse>> Dashboard(CancellationToken cancellationToken)
        => Ok(await financeTrackerService.GetDashboardSummaryAsync(WorkspaceId, UserId, cancellationToken));

    [HttpGet("monthly-summary")]
    public async Task<ActionResult<IReadOnlyCollection<MonthlySummaryItem>>> MonthlySummary(CancellationToken cancellationToken)
        => Ok(await financeTrackerService.GetMonthlySummaryAsync(WorkspaceId, UserId, cancellationToken));

    [HttpGet("category-breakdown")]
    public async Task<ActionResult<IReadOnlyCollection<CategoryBreakdownItem>>> CategoryBreakdown(CancellationToken cancellationToken)
        => Ok(await financeTrackerService.GetCategoryBreakdownAsync(WorkspaceId, UserId, cancellationToken));

    [HttpGet("budget-vs-actual")]
    public async Task<ActionResult<IReadOnlyCollection<BudgetActualItem>>> BudgetVsActual(CancellationToken cancellationToken)
        => Ok(await financeTrackerService.GetBudgetActualsAsync(WorkspaceId, UserId, cancellationToken));

    [HttpGet("savings-progress")]
    public async Task<ActionResult<IReadOnlyCollection<FinanceTracker.Application.Features.SavingsGoals.SavingsGoalResponse>>> SavingsProgress(CancellationToken cancellationToken)
        => Ok(await financeTrackerService.GetSavingsProgressAsync(WorkspaceId, UserId, cancellationToken));

    [HttpGet("account-balances")]
    public async Task<ActionResult<IReadOnlyCollection<AccountBalanceItem>>> AccountBalances(CancellationToken cancellationToken)
        => Ok(await financeTrackerService.GetAccountBalancesAsync(WorkspaceId, UserId, cancellationToken));
}
