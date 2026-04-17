using FinanceTracker.Application.Models;

namespace FinanceTracker.Application.Abstractions.Services;

public interface IJwtTokenService
{
    JwtTokenResult CreateToken(Guid userId, string email, string displayName, Guid? activeWorkspaceId);
}
