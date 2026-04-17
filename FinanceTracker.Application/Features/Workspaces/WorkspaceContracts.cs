using FinanceTracker.Domain.Enums;

namespace FinanceTracker.Application.Features.Workspaces;

public sealed record CreateWorkspaceRequest(string Name, string BaseCurrencyCode);
public sealed record InviteWorkspaceMemberRequest(string Email, string DisplayName, WorkspaceRole Role);
public sealed record SwitchWorkspaceRequest(Guid WorkspaceId);
public sealed record WorkspaceMemberResponse(Guid UserId, string Email, string DisplayName, WorkspaceRole Role);
public sealed record WorkspaceResponse(Guid Id, string Name, string BaseCurrencyCode, IReadOnlyCollection<WorkspaceMemberResponse> Members);
