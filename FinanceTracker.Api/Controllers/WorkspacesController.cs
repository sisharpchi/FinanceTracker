using FinanceTracker.Application.Abstractions.Services;
using FinanceTracker.Application.Features.Auth;
using FinanceTracker.Application.Features.Workspaces;
using Microsoft.AspNetCore.Mvc;

namespace FinanceTracker.Api.Controllers;

[Route("api/v1/workspaces")]
public sealed class WorkspacesController(ICurrentUserService currentUserService, IFinanceTrackerService financeTrackerService)
    : BaseWorkspaceController(currentUserService)
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyCollection<WorkspaceResponse>>> Get(CancellationToken cancellationToken)
        => Ok(await financeTrackerService.GetWorkspacesAsync(UserId, cancellationToken));

    [HttpPost]
    public async Task<ActionResult<WorkspaceResponse>> Create(CreateWorkspaceRequest request, CancellationToken cancellationToken)
        => Ok(await financeTrackerService.CreateWorkspaceAsync(UserId, request, cancellationToken));

    [HttpGet("{workspaceId:guid}/members")]
    public async Task<ActionResult<IReadOnlyCollection<WorkspaceMemberResponse>>> Members(Guid workspaceId, CancellationToken cancellationToken)
        => Ok(await financeTrackerService.GetWorkspaceMembersAsync(workspaceId, UserId, cancellationToken));

    [HttpPost("{workspaceId:guid}/members")]
    public async Task<ActionResult<WorkspaceMemberResponse>> Invite(Guid workspaceId, InviteWorkspaceMemberRequest request, CancellationToken cancellationToken)
        => Ok(await financeTrackerService.InviteWorkspaceMemberAsync(workspaceId, UserId, request, cancellationToken));

    [HttpPost("switch")]
    public async Task<ActionResult<AuthResponse>> Switch(SwitchWorkspaceRequest request, CancellationToken cancellationToken)
        => Ok(await financeTrackerService.SwitchWorkspaceAsync(UserId, request, cancellationToken));
}
