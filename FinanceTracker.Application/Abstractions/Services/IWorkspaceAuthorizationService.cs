using FinanceTracker.Domain.Enums;

namespace FinanceTracker.Application.Abstractions.Services;

public interface IWorkspaceAuthorizationService
{
    Task EnsureMemberAsync(Guid workspaceId, Guid userId, CancellationToken cancellationToken = default);
    Task EnsureRoleAsync(Guid workspaceId, Guid userId, WorkspaceRole minimumRole, CancellationToken cancellationToken = default);
}
