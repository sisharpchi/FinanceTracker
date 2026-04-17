namespace FinanceTracker.Infrastructure.Configuration;

public sealed class JwtOptions
{
    public const string SectionName = "Jwt";
    public string Issuer { get; set; } = "FinanceTracker";
    public string Audience { get; set; } = "FinanceTracker.Client";
    public string SecretKey { get; set; } = "super-secret-development-key-change-me-123456789";
    public int ExpiryMinutes { get; set; } = 60;
    public int RefreshTokenDays { get; set; } = 30;
}
