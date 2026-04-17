using FinanceTracker.Application.Features.Auth;
using FinanceTracker.Application.Features.Transactions;
using FinanceTracker.Infrastructure.Authentication;
using FinanceTracker.Infrastructure.Configuration;
using Microsoft.Extensions.Options;

namespace FinanceTracker.Tests;

public sealed class AuthAndValidationTests
{
    [Fact]
    public void JwtTokenService_IncludesWorkspaceClaim_WhenWorkspaceIsProvided()
    {
        var jwtService = new JwtTokenService(Options.Create(new JwtOptions
        {
            Issuer = "TestIssuer",
            Audience = "TestAudience",
            SecretKey = "a-very-long-test-secret-key-1234567890"
        }));

        var token = jwtService.CreateToken(Guid.NewGuid(), "user@example.com", "Test User", Guid.Parse("11111111-1111-1111-1111-111111111111"));

        Assert.Contains("ey", token.AccessToken);
        Assert.Equal(Guid.Parse("11111111-1111-1111-1111-111111111111"), token.ActiveWorkspaceId);
        Assert.False(string.IsNullOrWhiteSpace(token.RefreshToken));
    }

    [Fact]
    public async Task RegisterValidator_RejectsShortPasswords()
    {
        var validator = new RegisterRequestValidator();
        var result = await validator.ValidateAsync(new RegisterRequest("user@example.com", "short", "Test User"));

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.PropertyName == "Password");
    }

    [Fact]
    public async Task TransactionValidator_RejectsZeroAmount()
    {
        var validator = new CreateTransactionRequestValidator();
        var result = await validator.ValidateAsync(new CreateTransactionRequest(
            Guid.NewGuid(),
            null,
            null,
            null,
            FinanceTracker.Domain.Enums.TransactionType.Expense,
            0m,
            "USD",
            DateTime.UtcNow,
            "Zero amount",
            null,
            null));

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.PropertyName == "Amount");
    }
}
