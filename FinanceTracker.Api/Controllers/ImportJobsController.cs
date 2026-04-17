using FinanceTracker.Application.Abstractions.Services;
using FinanceTracker.Application.Features.Imports;
using Microsoft.AspNetCore.Mvc;

namespace FinanceTracker.Api.Controllers;

[Route("api/v1/import-jobs")]
public sealed class ImportJobsController(ICurrentUserService currentUserService, IFinanceTrackerService financeTrackerService)
    : BaseWorkspaceController(currentUserService)
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyCollection<ImportJobResponse>>> Get(CancellationToken cancellationToken)
        => Ok(await financeTrackerService.GetImportJobsAsync(WorkspaceId, UserId, cancellationToken));

    [HttpGet("{importJobId:guid}")]
    public async Task<ActionResult<ImportJobResponse>> GetById(Guid importJobId, CancellationToken cancellationToken)
        => Ok(await financeTrackerService.GetImportJobAsync(WorkspaceId, UserId, importJobId, cancellationToken));

    [HttpPost]
    public async Task<ActionResult<ImportJobResponse>> Create(CreateImportJobRequest request, CancellationToken cancellationToken)
        => Ok(await financeTrackerService.CreateImportJobAsync(WorkspaceId, UserId, request, cancellationToken));
}
