using FinanceTracker.Api.Extensions;
using FinanceTracker.Application.Abstractions.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FinanceTracker.Api.Controllers;

[ApiController]
[Authorize]
public abstract class BaseWorkspaceController(ICurrentUserService currentUserService) : ControllerBase
{
    protected Guid UserId => currentUserService.UserId;
    protected Guid WorkspaceId => HttpContext.GetRequiredWorkspaceId();
}
