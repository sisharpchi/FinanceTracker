using FinanceTracker.Application.Abstractions.Services;
using FinanceTracker.Application.Features.Categories;
using Microsoft.AspNetCore.Mvc;

namespace FinanceTracker.Api.Controllers;

[Route("api/v1/categories")]
public sealed class CategoriesController(ICurrentUserService currentUserService, IFinanceTrackerService financeTrackerService)
    : BaseWorkspaceController(currentUserService)
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyCollection<CategoryResponse>>> Get(CancellationToken cancellationToken)
        => Ok(await financeTrackerService.GetCategoriesAsync(WorkspaceId, UserId, cancellationToken));

    [HttpPost]
    public async Task<ActionResult<CategoryResponse>> Create(CreateCategoryRequest request, CancellationToken cancellationToken)
        => Ok(await financeTrackerService.CreateCategoryAsync(WorkspaceId, UserId, request, cancellationToken));

    [HttpPut("{categoryId:guid}")]
    public async Task<ActionResult<CategoryResponse>> Update(Guid categoryId, UpdateCategoryRequest request, CancellationToken cancellationToken)
        => Ok(await financeTrackerService.UpdateCategoryAsync(WorkspaceId, UserId, categoryId, request, cancellationToken));

    [HttpDelete("{categoryId:guid}")]
    public async Task<IActionResult> Delete(Guid categoryId, CancellationToken cancellationToken)
    {
        await financeTrackerService.DeleteCategoryAsync(WorkspaceId, UserId, categoryId, cancellationToken);
        return NoContent();
    }
}
