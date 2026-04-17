using FluentValidation;

namespace FinanceTracker.Application.Common;

public static class ValidationExceptionExtensions
{
    public static IDictionary<string, string[]> ToDictionary(this ValidationException exception)
    {
        return exception.Errors
            .GroupBy(x => x.PropertyName)
            .ToDictionary(
                g => g.Key,
                g => g.Select(x => x.ErrorMessage).Distinct().ToArray());
    }
}
