namespace FinanceTracker.Api.Extensions;

public static class HttpContextExtensions
{
    public static Guid GetRequiredWorkspaceId(this HttpContext httpContext)
    {
        if (httpContext.Request.Headers.TryGetValue("X-Workspace-Id", out var values) &&
            Guid.TryParse(values.FirstOrDefault(), out var workspaceId))
        {
            return workspaceId;
        }

        throw new InvalidOperationException("The X-Workspace-Id header is required for this endpoint.");
    }
}
