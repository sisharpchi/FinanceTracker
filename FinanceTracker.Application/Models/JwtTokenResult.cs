namespace FinanceTracker.Application.Models;

public sealed record JwtTokenResult(
    string AccessToken,
    string RefreshToken,
    DateTime ExpiresAtUtc,
    Guid? ActiveWorkspaceId);
