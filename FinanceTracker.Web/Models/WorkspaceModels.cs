using System.ComponentModel.DataAnnotations;

namespace FinanceTracker.Web.Models;

public sealed record WorkspaceMemberResponse(Guid UserId, string Email, string DisplayName, int Role);
public sealed record WorkspaceResponse(Guid Id, string Name, string BaseCurrencyCode, IReadOnlyCollection<WorkspaceMemberResponse> Members);
public sealed record SwitchWorkspaceRequest(Guid WorkspaceId);

public sealed class CreateWorkspaceModel
{
    [Required]
    public string Name { get; set; } = string.Empty;

    [Required, StringLength(3, MinimumLength = 3)]
    public string BaseCurrencyCode { get; set; } = "USD";
}

public sealed record CreateWorkspaceRequest(string Name, string BaseCurrencyCode);

public sealed class InviteMemberModel
{
    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string DisplayName { get; set; } = string.Empty;

    [Required]
    public int Role { get; set; } = 3;
}

public sealed record InviteWorkspaceMemberRequest(string Email, string DisplayName, int Role);
