using FinanceTracker.Web.Models;

namespace FinanceTracker.Web.Services;

public sealed class ApiException(string message, int statusCode = 0, IDictionary<string, string[]>? errors = null) : Exception(message)
{
    public int StatusCode { get; } = statusCode;
    public IDictionary<string, string[]>? Errors { get; } = errors;

    public static ApiException FromResponse(ApiErrorResponse? response)
        => new(response?.Detail ?? response?.Title ?? "Request failed.", response?.Status ?? 0, response?.Errors);
}
