namespace FinanceTracker.Application.Features.Auth;

public sealed record RegisterRequest(string Email, string Password, string DisplayName);
public sealed record LoginRequest(string Email, string Password, Guid? ActiveWorkspaceId);
public sealed record RefreshTokenRequest(string RefreshToken, Guid? ActiveWorkspaceId);
public sealed record LogoutRequest(string RefreshToken);
public sealed record AuthResponse(string AccessToken, string RefreshToken, DateTime ExpiresAtUtc, Guid? ActiveWorkspaceId);
