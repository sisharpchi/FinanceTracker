using FinanceTracker.Domain.Enums;

namespace FinanceTracker.Application.Features.Categories;

public sealed record CreateCategoryRequest(string Name, TransactionType Type, string? ColorHex);
public sealed record UpdateCategoryRequest(string Name, TransactionType Type, string? ColorHex, bool IsArchived);
public sealed record CategoryResponse(Guid Id, string Name, TransactionType Type, string? ColorHex, bool IsArchived);
