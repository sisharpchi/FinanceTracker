using FinanceTracker.Application.Abstractions.Services;
using FinanceTracker.Application.Features.Accounts;
using FinanceTracker.Application.Features.Auth;
using FinanceTracker.Application.Features.Workspaces;
using FinanceTracker.Domain.Entities;
using FinanceTracker.Domain.Enums;
using FinanceTracker.Infrastructure.Authentication;
using FinanceTracker.Infrastructure.Configuration;
using FinanceTracker.Infrastructure.Persistence;
using FinanceTracker.Infrastructure.Storage;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace FinanceTracker.Infrastructure;

public sealed partial class FinanceTrackerService(
    AppDbContext dbContext,
    UserManager<ApplicationUser> userManager,
    IJwtTokenService jwtTokenService,
    IWorkspaceAuthorizationService workspaceAuthorizationService,
    AttachmentStorageService attachmentStorageService,
    IOptions<JwtOptions> jwtOptions) : IFinanceTrackerService
{
    private readonly JwtOptions _jwtOptions = jwtOptions.Value;

    public async Task<AuthResponse> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken = default)
    {
        var user = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            UserName = request.Email,
            Email = request.Email,
            DisplayName = request.DisplayName,
            EmailConfirmed = true
        };

        var result = await userManager.CreateAsync(user, request.Password);
        if (!result.Succeeded)
        {
            throw new InvalidOperationException(string.Join("; ", result.Errors.Select(x => x.Description)));
        }

        return await IssueAuthResponseAsync(user, null, cancellationToken);
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        var user = await userManager.FindByEmailAsync(request.Email)
            ?? throw new UnauthorizedAccessException("Invalid email or password.");

        if (!await userManager.CheckPasswordAsync(user, request.Password))
        {
            throw new UnauthorizedAccessException("Invalid email or password.");
        }

        if (request.ActiveWorkspaceId.HasValue)
        {
            await workspaceAuthorizationService.EnsureMemberAsync(request.ActiveWorkspaceId.Value, user.Id, cancellationToken);
        }

        return await IssueAuthResponseAsync(user, request.ActiveWorkspaceId, cancellationToken);
    }

    public async Task<AuthResponse> RefreshAsync(RefreshTokenRequest request, CancellationToken cancellationToken = default)
    {
        var refreshToken = await dbContext.RefreshTokens.FirstOrDefaultAsync(x => x.Token == request.RefreshToken, cancellationToken)
            ?? throw new UnauthorizedAccessException("Refresh token is invalid.");

        if (refreshToken.IsRevoked || refreshToken.ExpiresAtUtc <= DateTime.UtcNow)
        {
            throw new UnauthorizedAccessException("Refresh token is expired or revoked.");
        }

        var user = await userManager.FindByIdAsync(refreshToken.UserId.ToString())
            ?? throw new UnauthorizedAccessException("User not found.");

        if (request.ActiveWorkspaceId.HasValue)
        {
            await workspaceAuthorizationService.EnsureMemberAsync(request.ActiveWorkspaceId.Value, user.Id, cancellationToken);
        }

        refreshToken.RevokedAtUtc = DateTime.UtcNow;
        await dbContext.SaveChangesAsync(cancellationToken);

        return await IssueAuthResponseAsync(user, request.ActiveWorkspaceId, cancellationToken);
    }

    public async Task LogoutAsync(LogoutRequest request, CancellationToken cancellationToken = default)
    {
        var refreshToken = await dbContext.RefreshTokens.FirstOrDefaultAsync(x => x.Token == request.RefreshToken, cancellationToken);
        if (refreshToken is null)
        {
            return;
        }

        refreshToken.RevokedAtUtc = DateTime.UtcNow;
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<WorkspaceResponse> CreateWorkspaceAsync(Guid userId, CreateWorkspaceRequest request, CancellationToken cancellationToken = default)
    {
        var user = await userManager.FindByIdAsync(userId.ToString()) ?? throw new UnauthorizedAccessException("User not found.");

        var workspace = new Workspace
        {
            Name = request.Name,
            BaseCurrencyCode = request.BaseCurrencyCode.ToUpperInvariant(),
            CreatedByUserId = userId
        };

        dbContext.Workspaces.Add(workspace);
        dbContext.WorkspaceMembers.Add(new WorkspaceMember
        {
            WorkspaceId = workspace.Id,
            UserId = userId,
            Email = user.Email ?? string.Empty,
            DisplayName = user.DisplayName,
            Role = WorkspaceRole.Owner,
            CreatedByUserId = userId
        });

        await dbContext.SaveChangesAsync(cancellationToken);
        return await GetWorkspaceAsync(workspace.Id, cancellationToken);
    }

    public async Task<IReadOnlyCollection<WorkspaceResponse>> GetWorkspacesAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var workspaces = await dbContext.Workspaces
            .Where(x => x.Members.Any(m => m.UserId == userId))
            .Include(x => x.Members)
            .ToListAsync(cancellationToken);

        return workspaces
            .Select(MapWorkspace)
            .ToList();
    }

    public async Task<IReadOnlyCollection<WorkspaceMemberResponse>> GetWorkspaceMembersAsync(Guid workspaceId, Guid userId, CancellationToken cancellationToken = default)
    {
        await workspaceAuthorizationService.EnsureMemberAsync(workspaceId, userId, cancellationToken);
        return await dbContext.WorkspaceMembers
            .Where(x => x.WorkspaceId == workspaceId)
            .Select(x => new WorkspaceMemberResponse(x.UserId, x.Email, x.DisplayName, x.Role))
            .ToListAsync(cancellationToken);
    }

    public async Task<WorkspaceMemberResponse> InviteWorkspaceMemberAsync(Guid workspaceId, Guid userId, InviteWorkspaceMemberRequest request, CancellationToken cancellationToken = default)
    {
        await workspaceAuthorizationService.EnsureRoleAsync(workspaceId, userId, WorkspaceRole.Admin, cancellationToken);

        var invitedUser = await userManager.FindByEmailAsync(request.Email);
        if (invitedUser is null)
        {
            invitedUser = new ApplicationUser
            {
                Id = Guid.NewGuid(),
                UserName = request.Email,
                Email = request.Email,
                DisplayName = request.DisplayName,
                EmailConfirmed = true
            };

            var createResult = await userManager.CreateAsync(invitedUser, $"Temp!{Guid.NewGuid():N}aA1");
            if (!createResult.Succeeded)
            {
                throw new InvalidOperationException(string.Join("; ", createResult.Errors.Select(x => x.Description)));
            }
        }

        var exists = await dbContext.WorkspaceMembers.AnyAsync(x => x.WorkspaceId == workspaceId && x.UserId == invitedUser.Id, cancellationToken);
        if (!exists)
        {
            dbContext.WorkspaceMembers.Add(new WorkspaceMember
            {
                WorkspaceId = workspaceId,
                UserId = invitedUser.Id,
                Email = invitedUser.Email ?? request.Email,
                DisplayName = invitedUser.DisplayName,
                Role = request.Role,
                CreatedByUserId = userId
            });

            await dbContext.SaveChangesAsync(cancellationToken);
        }

        return new WorkspaceMemberResponse(invitedUser.Id, invitedUser.Email ?? request.Email, invitedUser.DisplayName, request.Role);
    }

    public async Task<AuthResponse> SwitchWorkspaceAsync(Guid userId, SwitchWorkspaceRequest request, CancellationToken cancellationToken = default)
    {
        await workspaceAuthorizationService.EnsureMemberAsync(request.WorkspaceId, userId, cancellationToken);
        var user = await userManager.FindByIdAsync(userId.ToString()) ?? throw new UnauthorizedAccessException("User not found.");
        return await IssueAuthResponseAsync(user, request.WorkspaceId, cancellationToken);
    }

    public async Task<IReadOnlyCollection<AccountResponse>> GetAccountsAsync(Guid workspaceId, Guid userId, CancellationToken cancellationToken = default)
    {
        await workspaceAuthorizationService.EnsureMemberAsync(workspaceId, userId, cancellationToken);
        return await dbContext.Accounts.Where(x => x.WorkspaceId == workspaceId)
            .OrderBy(x => x.Name)
            .Select(x => new AccountResponse(x.Id, x.Name, x.CurrencyCode, x.Type, x.OpeningBalance, x.CurrentBalance, x.IsArchived))
            .ToListAsync(cancellationToken);
    }

    public async Task<AccountResponse> CreateAccountAsync(Guid workspaceId, Guid userId, CreateAccountRequest request, CancellationToken cancellationToken = default)
    {
        await workspaceAuthorizationService.EnsureMemberAsync(workspaceId, userId, cancellationToken);
        var account = new Account
        {
            WorkspaceId = workspaceId,
            Name = request.Name,
            CurrencyCode = request.CurrencyCode.ToUpperInvariant(),
            Type = request.Type,
            OpeningBalance = request.OpeningBalance,
            CurrentBalance = request.OpeningBalance,
            CreatedByUserId = userId
        };

        dbContext.Accounts.Add(account);
        await dbContext.SaveChangesAsync(cancellationToken);
        return MapAccount(account);
    }

    public async Task<AccountResponse> UpdateAccountAsync(Guid workspaceId, Guid userId, Guid accountId, UpdateAccountRequest request, CancellationToken cancellationToken = default)
    {
        await workspaceAuthorizationService.EnsureMemberAsync(workspaceId, userId, cancellationToken);
        var account = await FindWorkspaceEntityAsync(dbContext.Accounts, workspaceId, accountId, cancellationToken);
        account.Name = request.Name;
        account.CurrencyCode = request.CurrencyCode.ToUpperInvariant();
        account.Type = request.Type;
        account.OpeningBalance = request.OpeningBalance;
        account.IsArchived = request.IsArchived;
        account.UpdatedAtUtc = DateTime.UtcNow;
        await dbContext.SaveChangesAsync(cancellationToken);
        return MapAccount(account);
    }

    public async Task DeleteAccountAsync(Guid workspaceId, Guid userId, Guid accountId, CancellationToken cancellationToken = default)
    {
        await workspaceAuthorizationService.EnsureMemberAsync(workspaceId, userId, cancellationToken);
        var account = await FindWorkspaceEntityAsync(dbContext.Accounts, workspaceId, accountId, cancellationToken);
        dbContext.Accounts.Remove(account);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    private async Task<AuthResponse> IssueAuthResponseAsync(ApplicationUser user, Guid? activeWorkspaceId, CancellationToken cancellationToken)
    {
        var tokenResult = jwtTokenService.CreateToken(user.Id, user.Email ?? string.Empty, user.DisplayName, activeWorkspaceId);
        dbContext.RefreshTokens.Add(new RefreshToken
        {
            UserId = user.Id,
            Token = tokenResult.RefreshToken,
            ExpiresAtUtc = DateTime.UtcNow.AddDays(_jwtOptions.RefreshTokenDays)
        });

        await dbContext.SaveChangesAsync(cancellationToken);
        return new AuthResponse(tokenResult.AccessToken, tokenResult.RefreshToken, tokenResult.ExpiresAtUtc, tokenResult.ActiveWorkspaceId);
    }

    private async Task<WorkspaceResponse> GetWorkspaceAsync(Guid workspaceId, CancellationToken cancellationToken)
    {
        var workspace = await dbContext.Workspaces
            .Include(w => w.Members)
            .FirstAsync(w => w.Id == workspaceId, cancellationToken);

        return MapWorkspace(workspace);
    }

    private static WorkspaceResponse MapWorkspace(Workspace workspace)
        => new(
            workspace.Id,
            workspace.Name,
            workspace.BaseCurrencyCode,
            workspace.Members
                .OrderBy(m => m.DisplayName)
                .Select(m => new WorkspaceMemberResponse(m.UserId, m.Email, m.DisplayName, m.Role))
                .ToList());
}
