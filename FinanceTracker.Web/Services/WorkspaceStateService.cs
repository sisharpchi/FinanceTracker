using FinanceTracker.Web.Models;

namespace FinanceTracker.Web.Services;

public sealed class WorkspaceStateService(AuthStateService authStateService)
{
    public event Action? Changed;
    public IReadOnlyCollection<WorkspaceResponse> Workspaces { get; private set; } = [];
    public Guid? ActiveWorkspaceId => authStateService.Session?.ActiveWorkspaceId;

    public async Task LoadAsync(FinanceApiClient apiClient)
    {
        try
        {
            Workspaces = await apiClient.GetWorkspacesAsync();
        }
        catch (ApiException)
        {
            Workspaces = [];
        }

        Changed?.Invoke();
    }

    public async Task SwitchAsync(Guid workspaceId, FinanceApiClient apiClient)
    {
        var auth = await apiClient.SwitchWorkspaceAsync(workspaceId);
        var current = authStateService.Session ?? new SessionModel();
        current.AccessToken = auth.AccessToken;
        current.RefreshToken = auth.RefreshToken;
        current.ExpiresAtUtc = auth.ExpiresAtUtc;
        current.ActiveWorkspaceId = auth.ActiveWorkspaceId;
        await authStateService.SetSessionAsync(current);
        Changed?.Invoke();
    }
}
