using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;

namespace FinanceTracker.Web.Services;

public sealed class AppAuthenticationStateProvider : AuthenticationStateProvider, IDisposable
{
    private static readonly ClaimsPrincipal Anonymous = new(new ClaimsIdentity());
    private readonly AuthStateService _authStateService;

    public AppAuthenticationStateProvider(AuthStateService authStateService)
    {
        _authStateService = authStateService;
        _authStateService.Changed += OnChanged;
    }

    public override Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        var session = _authStateService.Session;
        if (session is null || string.IsNullOrWhiteSpace(session.AccessToken))
        {
            return Task.FromResult(new AuthenticationState(Anonymous));
        }

        var claims = new List<Claim>
        {
            new(ClaimTypes.Email, session.Email),
            new(ClaimTypes.Name, string.IsNullOrWhiteSpace(session.DisplayName) ? session.Email : session.DisplayName)
        };

        if (session.ActiveWorkspaceId.HasValue)
        {
            claims.Add(new Claim("active_workspace_id", session.ActiveWorkspaceId.Value.ToString()));
        }

        return Task.FromResult(new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity(claims, "FinanceTrackerAuth"))));
    }

    private void OnChanged()
        => NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());

    public void Dispose()
        => _authStateService.Changed -= OnChanged;
}
