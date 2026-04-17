using FinanceTracker.Application.Common;
using FinanceTracker.Application.Features.Accounts;
using FinanceTracker.Application.Features.Attachments;
using FinanceTracker.Application.Features.Auth;
using FinanceTracker.Application.Features.Budgets;
using FinanceTracker.Application.Features.Categories;
using FinanceTracker.Application.Features.ExchangeRates;
using FinanceTracker.Application.Features.Imports;
using FinanceTracker.Application.Features.RecurringTransactions;
using FinanceTracker.Application.Features.Reports;
using FinanceTracker.Application.Features.SavingsGoals;
using FinanceTracker.Application.Features.Transactions;
using FinanceTracker.Application.Features.Workspaces;

namespace FinanceTracker.Application.Abstractions.Services;

public interface IFinanceTrackerService
{
    Task<AuthResponse> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken = default);
    Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default);
    Task<AuthResponse> RefreshAsync(RefreshTokenRequest request, CancellationToken cancellationToken = default);
    Task LogoutAsync(LogoutRequest request, CancellationToken cancellationToken = default);

    Task<WorkspaceResponse> CreateWorkspaceAsync(Guid userId, CreateWorkspaceRequest request, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<WorkspaceResponse>> GetWorkspacesAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<WorkspaceMemberResponse>> GetWorkspaceMembersAsync(Guid workspaceId, Guid userId, CancellationToken cancellationToken = default);
    Task<WorkspaceMemberResponse> InviteWorkspaceMemberAsync(Guid workspaceId, Guid userId, InviteWorkspaceMemberRequest request, CancellationToken cancellationToken = default);
    Task<AuthResponse> SwitchWorkspaceAsync(Guid userId, SwitchWorkspaceRequest request, CancellationToken cancellationToken = default);

    Task<IReadOnlyCollection<AccountResponse>> GetAccountsAsync(Guid workspaceId, Guid userId, CancellationToken cancellationToken = default);
    Task<AccountResponse> CreateAccountAsync(Guid workspaceId, Guid userId, CreateAccountRequest request, CancellationToken cancellationToken = default);
    Task<AccountResponse> UpdateAccountAsync(Guid workspaceId, Guid userId, Guid accountId, UpdateAccountRequest request, CancellationToken cancellationToken = default);
    Task DeleteAccountAsync(Guid workspaceId, Guid userId, Guid accountId, CancellationToken cancellationToken = default);

    Task<IReadOnlyCollection<CategoryResponse>> GetCategoriesAsync(Guid workspaceId, Guid userId, CancellationToken cancellationToken = default);
    Task<CategoryResponse> CreateCategoryAsync(Guid workspaceId, Guid userId, CreateCategoryRequest request, CancellationToken cancellationToken = default);
    Task<CategoryResponse> UpdateCategoryAsync(Guid workspaceId, Guid userId, Guid categoryId, UpdateCategoryRequest request, CancellationToken cancellationToken = default);
    Task DeleteCategoryAsync(Guid workspaceId, Guid userId, Guid categoryId, CancellationToken cancellationToken = default);

    Task<PagedResult<TransactionResponse>> GetTransactionsAsync(Guid workspaceId, Guid userId, TransactionFilter filter, CancellationToken cancellationToken = default);
    Task<TransactionResponse> GetTransactionAsync(Guid workspaceId, Guid userId, Guid transactionId, CancellationToken cancellationToken = default);
    Task<TransactionResponse> CreateTransactionAsync(Guid workspaceId, Guid userId, CreateTransactionRequest request, CancellationToken cancellationToken = default);
    Task<TransactionResponse> UpdateTransactionAsync(Guid workspaceId, Guid userId, Guid transactionId, UpdateTransactionRequest request, CancellationToken cancellationToken = default);
    Task DeleteTransactionAsync(Guid workspaceId, Guid userId, Guid transactionId, CancellationToken cancellationToken = default);

    Task<IReadOnlyCollection<BudgetResponse>> GetBudgetsAsync(Guid workspaceId, Guid userId, CancellationToken cancellationToken = default);
    Task<BudgetResponse> CreateBudgetAsync(Guid workspaceId, Guid userId, CreateBudgetRequest request, CancellationToken cancellationToken = default);
    Task<BudgetResponse> UpdateBudgetAsync(Guid workspaceId, Guid userId, Guid budgetId, UpdateBudgetRequest request, CancellationToken cancellationToken = default);
    Task DeleteBudgetAsync(Guid workspaceId, Guid userId, Guid budgetId, CancellationToken cancellationToken = default);

    Task<IReadOnlyCollection<SavingsGoalResponse>> GetSavingsGoalsAsync(Guid workspaceId, Guid userId, CancellationToken cancellationToken = default);
    Task<SavingsGoalResponse> CreateSavingsGoalAsync(Guid workspaceId, Guid userId, CreateSavingsGoalRequest request, CancellationToken cancellationToken = default);
    Task<SavingsGoalResponse> UpdateSavingsGoalAsync(Guid workspaceId, Guid userId, Guid goalId, UpdateSavingsGoalRequest request, CancellationToken cancellationToken = default);
    Task DeleteSavingsGoalAsync(Guid workspaceId, Guid userId, Guid goalId, CancellationToken cancellationToken = default);

    Task<IReadOnlyCollection<RecurringTransactionResponse>> GetRecurringTransactionsAsync(Guid workspaceId, Guid userId, CancellationToken cancellationToken = default);
    Task<RecurringTransactionResponse> CreateRecurringTransactionAsync(Guid workspaceId, Guid userId, CreateRecurringTransactionRequest request, CancellationToken cancellationToken = default);
    Task<RecurringTransactionResponse> UpdateRecurringTransactionAsync(Guid workspaceId, Guid userId, Guid recurringTransactionId, UpdateRecurringTransactionRequest request, CancellationToken cancellationToken = default);
    Task DeleteRecurringTransactionAsync(Guid workspaceId, Guid userId, Guid recurringTransactionId, CancellationToken cancellationToken = default);

    Task<AttachmentUploadLinkResponse> CreateAttachmentAsync(Guid workspaceId, Guid userId, CreateAttachmentRequest request, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<AttachmentResponse>> GetAttachmentsAsync(Guid workspaceId, Guid userId, Guid? transactionId, CancellationToken cancellationToken = default);
    Task DeleteAttachmentAsync(Guid workspaceId, Guid userId, Guid attachmentId, CancellationToken cancellationToken = default);

    Task<ImportJobResponse> CreateImportJobAsync(Guid workspaceId, Guid userId, CreateImportJobRequest request, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<ImportJobResponse>> GetImportJobsAsync(Guid workspaceId, Guid userId, CancellationToken cancellationToken = default);
    Task<ImportJobResponse> GetImportJobAsync(Guid workspaceId, Guid userId, Guid importJobId, CancellationToken cancellationToken = default);

    Task<IReadOnlyCollection<ExchangeRateResponse>> GetExchangeRatesAsync(Guid workspaceId, Guid userId, CancellationToken cancellationToken = default);
    Task<ExchangeRateResponse> CreateExchangeRateAsync(Guid workspaceId, Guid userId, CreateExchangeRateRequest request, CancellationToken cancellationToken = default);

    Task<DashboardSummaryResponse> GetDashboardSummaryAsync(Guid workspaceId, Guid userId, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<MonthlySummaryItem>> GetMonthlySummaryAsync(Guid workspaceId, Guid userId, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<CategoryBreakdownItem>> GetCategoryBreakdownAsync(Guid workspaceId, Guid userId, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<BudgetActualItem>> GetBudgetActualsAsync(Guid workspaceId, Guid userId, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<SavingsGoalResponse>> GetSavingsProgressAsync(Guid workspaceId, Guid userId, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<AccountBalanceItem>> GetAccountBalancesAsync(Guid workspaceId, Guid userId, CancellationToken cancellationToken = default);
}
