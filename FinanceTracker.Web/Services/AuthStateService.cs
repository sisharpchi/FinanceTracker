using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using FinanceTracker.Web.Models;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;

namespace FinanceTracker.Web.Services;

public sealed class AuthStateService(ProtectedLocalStorage storage)
{
    private const string StorageKey = "finance-tracker-session";
    private SessionModel? _session;

    public event Action? Changed;
    public bool IsInitialized { get; private set; }
    public SessionModel? Session => _session;
    public bool IsAuthenticated => _session is not null && !string.IsNullOrWhiteSpace(_session.AccessToken);

    public async Task InitializeAsync()
    {
        if (IsInitialized)
        {
            return;
        }

        try
        {
            var result = await storage.GetAsync<SessionModel>(StorageKey);
            if (result.Success && result.Value is not null)
            {
                _session = result.Value;
                PopulateIdentityFields(_session);
            }
        }
        catch
        {
            _session = null;
        }

        IsInitialized = true;
        Changed?.Invoke();
    }

    public async Task SetSessionAsync(SessionModel session)
    {
        PopulateIdentityFields(session);
        _session = session;
        await storage.SetAsync(StorageKey, session);
        IsInitialized = true;
        Changed?.Invoke();
    }

    public async Task ClearAsync()
    {
        _session = null;
        await storage.DeleteAsync(StorageKey);
        IsInitialized = true;
        Changed?.Invoke();
    }

    public async Task<bool> TryRefreshAsync(HttpClient anonymousClient)
    {
        if (_session is null || string.IsNullOrWhiteSpace(_session.RefreshToken))
        {
            return false;
        }

        try
        {
            var response = await anonymousClient.PostAsJsonAsync("api/v1/auth/refresh", new RefreshTokenRequest(_session.RefreshToken, _session.ActiveWorkspaceId));
            if (!response.IsSuccessStatusCode)
            {
                await ClearAsync();
                return false;
            }

            var payload = await response.Content.ReadFromJsonAsync<AuthResponse>();
            if (payload is null)
            {
                await ClearAsync();
                return false;
            }

            await SetSessionAsync(new SessionModel
            {
                AccessToken = payload.AccessToken,
                RefreshToken = payload.RefreshToken,
                ExpiresAtUtc = payload.ExpiresAtUtc,
                ActiveWorkspaceId = payload.ActiveWorkspaceId,
                Email = _session.Email,
                DisplayName = _session.DisplayName
            });

            return true;
        }
        catch
        {
            await ClearAsync();
            return false;
        }
    }

    public async Task UpdateWorkspaceAsync(Guid workspaceId)
    {
        if (_session is null)
        {
            return;
        }

        _session.ActiveWorkspaceId = workspaceId;
        await storage.SetAsync(StorageKey, _session);
        Changed?.Invoke();
    }

    private static void PopulateIdentityFields(SessionModel session)
    {
        if (string.IsNullOrWhiteSpace(session.AccessToken))
        {
            return;
        }

        var token = new JwtSecurityTokenHandler().ReadJwtToken(session.AccessToken);
        session.Email = token.Claims.FirstOrDefault(x => x.Type == ClaimTypes.Email)?.Value
            ?? token.Claims.FirstOrDefault(x => x.Type == "email")?.Value
            ?? session.Email;
        session.DisplayName = token.Claims.FirstOrDefault(x => x.Type == ClaimTypes.Name)?.Value
            ?? token.Claims.FirstOrDefault(x => x.Type == "unique_name")?.Value
            ?? session.DisplayName;
        var rawUserId = token.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier)?.Value
            ?? token.Claims.FirstOrDefault(x => x.Type == "sub")?.Value;
        if (Guid.TryParse(rawUserId, out var userId))
        {
            session.UserId = userId;
        }
    }
}
