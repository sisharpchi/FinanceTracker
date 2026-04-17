namespace FinanceTracker.Web.Models;

public sealed class ApiErrorResponse
{
    public string? Title { get; set; }
    public int Status { get; set; }
    public string? Detail { get; set; }
    public Dictionary<string, string[]>? Errors { get; set; }
}
