using System.Security.Claims;
using FinanceTracker.Application.Abstractions.Services;
using Microsoft.AspNetCore.Http;

namespace FinanceTracker.Infrastructure.Authentication;

public sealed class CurrentUserService(IHttpContextAccessor httpContextAccessor) : ICurrentUserService
{
    public Guid UserId => Guid.TryParse(httpContextAccessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId)
        ? userId
        : Guid.Empty;

    public string Email => httpContextAccessor.HttpContext?.User.FindFirstValue(ClaimTypes.Email) ?? string.Empty;

    public Guid? ActiveWorkspaceId => Guid.TryParse(httpContextAccessor.HttpContext?.User.FindFirstValue("active_workspace_id"), out var workspaceId)
        ? workspaceId
        : null;

    public bool IsAuthenticated => httpContextAccessor.HttpContext?.User.Identity?.IsAuthenticated ?? false;
}
