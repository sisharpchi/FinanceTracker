using FinanceTracker.Application.Abstractions.Services;
using FinanceTracker.Application.Features.Attachments;
using Microsoft.AspNetCore.Mvc;

namespace FinanceTracker.Api.Controllers;

[Route("api/v1/attachments")]
public sealed class AttachmentsController(ICurrentUserService currentUserService, IFinanceTrackerService financeTrackerService)
    : BaseWorkspaceController(currentUserService)
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyCollection<AttachmentResponse>>> Get([FromQuery] Guid? transactionId, CancellationToken cancellationToken)
        => Ok(await financeTrackerService.GetAttachmentsAsync(WorkspaceId, UserId, transactionId, cancellationToken));

    [HttpPost]
    public async Task<ActionResult<AttachmentUploadLinkResponse>> Create(CreateAttachmentRequest request, CancellationToken cancellationToken)
        => Ok(await financeTrackerService.CreateAttachmentAsync(WorkspaceId, UserId, request, cancellationToken));

    [HttpDelete("{attachmentId:guid}")]
    public async Task<IActionResult> Delete(Guid attachmentId, CancellationToken cancellationToken)
    {
        await financeTrackerService.DeleteAttachmentAsync(WorkspaceId, UserId, attachmentId, cancellationToken);
        return NoContent();
    }
}
