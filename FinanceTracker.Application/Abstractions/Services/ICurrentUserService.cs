namespace FinanceTracker.Application.Abstractions.Services;

public interface ICurrentUserService
{
    Guid UserId { get; }
    string Email { get; }
    Guid? ActiveWorkspaceId { get; }
    bool IsAuthenticated { get; }
}
