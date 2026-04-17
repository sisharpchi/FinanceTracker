using System.ComponentModel.DataAnnotations;

namespace FinanceTracker.Web.Models;

public sealed class SessionModel
{
    public Guid? UserId { get; set; }
    public string AccessToken { get; set; } = string.Empty;
    public string RefreshToken { get; set; } = string.Empty;
    public DateTime ExpiresAtUtc { get; set; }
    public Guid? ActiveWorkspaceId { get; set; }
    public string Email { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
}

public sealed class LoginFormModel
{
    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;
}

public sealed class RegisterFormModel
{
    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required, MinLength(8)]
    public string Password { get; set; } = string.Empty;

    [Required]
    public string DisplayName { get; set; } = string.Empty;
}

public sealed record LoginRequest(string Email, string Password, Guid? ActiveWorkspaceId);
public sealed record RegisterRequest(string Email, string Password, string DisplayName);
public sealed record RefreshTokenRequest(string RefreshToken, Guid? ActiveWorkspaceId);
public sealed record LogoutRequest(string RefreshToken);
public sealed record AuthResponse(string AccessToken, string RefreshToken, DateTime ExpiresAtUtc, Guid? ActiveWorkspaceId);
