using FluentValidation;

namespace FinanceTracker.Application.Features.Workspaces;

public sealed class CreateWorkspaceRequestValidator : AbstractValidator<CreateWorkspaceRequest>
{
    public CreateWorkspaceRequestValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(150);
        RuleFor(x => x.BaseCurrencyCode).NotEmpty().Length(3);
    }
}
