using FinanceTracker.Application.Abstractions.Services;
using FinanceTracker.Domain.Enums;
using FinanceTracker.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FinanceTracker.Infrastructure.Authentication;

public sealed class WorkspaceAuthorizationService(AppDbContext dbContext) : IWorkspaceAuthorizationService
{
    public async Task EnsureMemberAsync(Guid workspaceId, Guid userId, CancellationToken cancellationToken = default)
    {
        var isMember = await dbContext.WorkspaceMembers.AnyAsync(x => x.WorkspaceId == workspaceId && x.UserId == userId, cancellationToken);
        if (!isMember)
        {
            throw new UnauthorizedAccessException("The current user does not belong to this workspace.");
        }
    }

    public async Task EnsureRoleAsync(Guid workspaceId, Guid userId, WorkspaceRole minimumRole, CancellationToken cancellationToken = default)
    {
        var membership = await dbContext.WorkspaceMembers
            .Where(x => x.WorkspaceId == workspaceId && x.UserId == userId)
            .Select(x => (WorkspaceRole?)x.Role)
            .FirstOrDefaultAsync(cancellationToken);

        if (!membership.HasValue)
        {
            throw new UnauthorizedAccessException("The current user does not belong to this workspace.");
        }

        if (membership.Value > minimumRole)
        {
            throw new UnauthorizedAccessException("The current user does not have the required workspace role.");
        }
    }
}
