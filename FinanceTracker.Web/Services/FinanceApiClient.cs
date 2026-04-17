using System.Net.Http.Json;
using FinanceTracker.Web.Models;

namespace FinanceTracker.Web.Services;

public sealed class FinanceApiClient(
    IHttpClientFactory httpClientFactory,
    ToastService toastService,
    AuthStateService authStateService,
    WorkspaceStateService workspaceStateService)
{
    private HttpClient Client => httpClientFactory.CreateClient("Api");
    private HttpClient AnonymousClient => httpClientFactory.CreateClient("Api.Anonymous");

    public async Task<AuthResponse> LoginAsync(LoginRequest request) => await PostAnonymousAsync<AuthResponse>("api/v1/auth/login", request);
    public async Task<AuthResponse> RegisterAsync(RegisterRequest request) => await PostAnonymousAsync<AuthResponse>("api/v1/auth/register", request);
    public async Task LogoutAsync(LogoutRequest request) => await PostAnonymousAsync("api/v1/auth/logout", request);
    public async Task<AuthResponse> SwitchWorkspaceAsync(Guid workspaceId) => await PostAsync<AuthResponse>("api/v1/workspaces/switch", new SwitchWorkspaceRequest(workspaceId));

    public async Task<IReadOnlyCollection<WorkspaceResponse>> GetWorkspacesAsync() => await GetAsync<IReadOnlyCollection<WorkspaceResponse>>("api/v1/workspaces");
    public async Task<WorkspaceResponse> CreateWorkspaceAsync(CreateWorkspaceRequest request) => await PostAsync<WorkspaceResponse>("api/v1/workspaces", request);
    public async Task<IReadOnlyCollection<WorkspaceMemberResponse>> GetWorkspaceMembersAsync(Guid workspaceId) => await GetAsync<IReadOnlyCollection<WorkspaceMemberResponse>>($"api/v1/workspaces/{workspaceId}/members");
    public async Task<WorkspaceMemberResponse> InviteMemberAsync(Guid workspaceId, InviteWorkspaceMemberRequest request) => await PostAsync<WorkspaceMemberResponse>($"api/v1/workspaces/{workspaceId}/members", request);

    public async Task<IReadOnlyCollection<AccountResponse>> GetAccountsAsync() => await GetAsync<IReadOnlyCollection<AccountResponse>>("api/v1/accounts");
    public async Task<AccountResponse> SaveAccountAsync(AccountEditModel model)
        => model.Id.HasValue
            ? await PutAsync<AccountResponse>($"api/v1/accounts/{model.Id}", model)
            : await PostAsync<AccountResponse>("api/v1/accounts", new { model.Name, model.CurrencyCode, model.Type, model.OpeningBalance });
    public async Task DeleteAccountAsync(Guid id) => await DeleteAsync($"api/v1/accounts/{id}");

    public async Task<IReadOnlyCollection<CategoryResponse>> GetCategoriesAsync() => await GetAsync<IReadOnlyCollection<CategoryResponse>>("api/v1/categories");
    public async Task<CategoryResponse> SaveCategoryAsync(CategoryEditModel model)
        => model.Id.HasValue
            ? await PutAsync<CategoryResponse>($"api/v1/categories/{model.Id}", model)
            : await PostAsync<CategoryResponse>("api/v1/categories", new { model.Name, model.Type, model.ColorHex });
    public async Task DeleteCategoryAsync(Guid id) => await DeleteAsync($"api/v1/categories/{id}");

    public async Task<PagedResult<TransactionResponse>> GetTransactionsAsync(TransactionFilterModel? filter = null)
    {
        var query = new List<string>();
        if (filter?.AccountId is Guid accountId) query.Add($"accountId={Uri.EscapeDataString(accountId.ToString())}");
        if (filter?.CategoryId is Guid categoryId) query.Add($"categoryId={Uri.EscapeDataString(categoryId.ToString())}");
        if (filter?.FromUtc is DateTime fromUtc) query.Add($"fromUtc={Uri.EscapeDataString(fromUtc.ToString("O"))}");
        if (filter?.ToUtc is DateTime toUtc) query.Add($"toUtc={Uri.EscapeDataString(toUtc.ToString("O"))}");
        if (filter?.Type is int type) query.Add($"type={type}");
        if (filter is not null)
        {
            query.Add($"page={Math.Max(1, filter.Page)}");
            query.Add($"pageSize={Math.Max(1, filter.PageSize)}");
        }

        var suffix = query.Count == 0 ? string.Empty : $"?{string.Join("&", query)}";
        return await GetAsync<PagedResult<TransactionResponse>>($"api/v1/transactions{suffix}");
    }
    public async Task<TransactionResponse> GetTransactionAsync(Guid id) => await GetAsync<TransactionResponse>($"api/v1/transactions/{id}");
    public async Task<TransactionResponse> SaveTransactionAsync(TransactionEditModel model)
        => model.Id.HasValue
            ? await PutAsync<TransactionResponse>($"api/v1/transactions/{model.Id}", model)
            : await PostAsync<TransactionResponse>("api/v1/transactions", model);
    public async Task DeleteTransactionAsync(Guid id) => await DeleteAsync($"api/v1/transactions/{id}");

    public async Task<IReadOnlyCollection<BudgetResponse>> GetBudgetsAsync() => await GetAsync<IReadOnlyCollection<BudgetResponse>>("api/v1/budgets");
    public async Task<BudgetResponse> SaveBudgetAsync(BudgetEditModel model)
        => model.Id.HasValue
            ? await PutAsync<BudgetResponse>($"api/v1/budgets/{model.Id}", model)
            : await PostAsync<BudgetResponse>("api/v1/budgets", model);
    public async Task DeleteBudgetAsync(Guid id) => await DeleteAsync($"api/v1/budgets/{id}");

    public async Task<IReadOnlyCollection<SavingsGoalResponse>> GetSavingsGoalsAsync() => await GetAsync<IReadOnlyCollection<SavingsGoalResponse>>("api/v1/savings-goals");
    public async Task<SavingsGoalResponse> SaveSavingsGoalAsync(SavingsGoalEditModel model)
        => model.Id.HasValue
            ? await PutAsync<SavingsGoalResponse>($"api/v1/savings-goals/{model.Id}", model)
            : await PostAsync<SavingsGoalResponse>("api/v1/savings-goals", model);
    public async Task DeleteSavingsGoalAsync(Guid id) => await DeleteAsync($"api/v1/savings-goals/{id}");

    public async Task<IReadOnlyCollection<RecurringTransactionResponse>> GetRecurringTransactionsAsync() => await GetAsync<IReadOnlyCollection<RecurringTransactionResponse>>("api/v1/recurring-transactions");
    public async Task<RecurringTransactionResponse> SaveRecurringTransactionAsync(RecurringTransactionEditModel model)
        => model.Id.HasValue
            ? await PutAsync<RecurringTransactionResponse>($"api/v1/recurring-transactions/{model.Id}", model)
            : await PostAsync<RecurringTransactionResponse>("api/v1/recurring-transactions", model);
    public async Task DeleteRecurringTransactionAsync(Guid id) => await DeleteAsync($"api/v1/recurring-transactions/{id}");

    public async Task<IReadOnlyCollection<AttachmentResponse>> GetAttachmentsAsync(Guid? transactionId = null)
    {
        var uri = transactionId.HasValue
            ? $"api/v1/attachments?transactionId={Uri.EscapeDataString(transactionId.Value.ToString())}"
            : "api/v1/attachments";
        return await GetAsync<IReadOnlyCollection<AttachmentResponse>>(uri);
    }
    public async Task<AttachmentUploadLinkResponse> CreateAttachmentAsync(AttachmentCreateModel model) => await PostAsync<AttachmentUploadLinkResponse>("api/v1/attachments", model);
    public async Task DeleteAttachmentAsync(Guid id) => await DeleteAsync($"api/v1/attachments/{id}");

    public async Task<IReadOnlyCollection<ImportJobResponse>> GetImportJobsAsync() => await GetAsync<IReadOnlyCollection<ImportJobResponse>>("api/v1/import-jobs");
    public async Task<ImportJobResponse> GetImportJobAsync(Guid id) => await GetAsync<ImportJobResponse>($"api/v1/import-jobs/{id}");
    public async Task<ImportJobResponse> CreateImportJobAsync(ImportJobCreateModel model) => await PostAsync<ImportJobResponse>("api/v1/import-jobs", model);

    public async Task<IReadOnlyCollection<ExchangeRateResponse>> GetExchangeRatesAsync() => await GetAsync<IReadOnlyCollection<ExchangeRateResponse>>("api/v1/exchange-rates");
    public async Task<ExchangeRateResponse> CreateExchangeRateAsync(ExchangeRateEditModel model) => await PostAsync<ExchangeRateResponse>("api/v1/exchange-rates", model);

    public async Task<DashboardSummaryResponse> GetDashboardAsync() => await GetAsync<DashboardSummaryResponse>("api/v1/reports/dashboard");
    public async Task<IReadOnlyCollection<MonthlySummaryItem>> GetMonthlySummaryAsync() => await GetAsync<IReadOnlyCollection<MonthlySummaryItem>>("api/v1/reports/monthly-summary");
    public async Task<IReadOnlyCollection<CategoryBreakdownItem>> GetCategoryBreakdownAsync() => await GetAsync<IReadOnlyCollection<CategoryBreakdownItem>>("api/v1/reports/category-breakdown");
    public async Task<IReadOnlyCollection<BudgetActualItem>> GetBudgetActualsAsync() => await GetAsync<IReadOnlyCollection<BudgetActualItem>>("api/v1/reports/budget-vs-actual");
    public async Task<IReadOnlyCollection<SavingsGoalResponse>> GetSavingsProgressAsync() => await GetAsync<IReadOnlyCollection<SavingsGoalResponse>>("api/v1/reports/savings-progress");
    public async Task<IReadOnlyCollection<AccountBalanceItem>> GetAccountBalancesAsync() => await GetAsync<IReadOnlyCollection<AccountBalanceItem>>("api/v1/reports/account-balances");

    private async Task<T> GetAsync<T>(string uri) => await SendAuthorizedAsync<T>(HttpMethod.Get, uri);
    private async Task<T> PostAsync<T>(string uri, object request) => await SendAuthorizedAsync<T>(HttpMethod.Post, uri, request);
    private async Task<T> PutAsync<T>(string uri, object request) => await SendAuthorizedAsync<T>(HttpMethod.Put, uri, request);
    private async Task DeleteAsync(string uri) => await SendAuthorizedAsync<object?>(HttpMethod.Delete, uri, null, false);
    private async Task<T> PostAnonymousAsync<T>(string uri, object request) => await SendAsync<T>(() => AnonymousClient.PostAsJsonAsync(uri, request));
    private async Task PostAnonymousAsync(string uri, object request) => await SendAsync<object?>(() => AnonymousClient.PostAsJsonAsync(uri, request), false);

    private async Task<T> SendAuthorizedAsync<T>(HttpMethod method, string uri, object? payload = null, bool expectPayload = true)
    {
        using var request = new HttpRequestMessage(method, uri);
        if (payload is not null)
        {
            request.Content = JsonContent.Create(payload);
        }

        AttachAuthHeaders(request);
        var response = await Client.SendAsync(request);
        if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
        {
            var refreshed = await authStateService.TryRefreshAsync(AnonymousClient);
            if (refreshed)
            {
                using var retry = new HttpRequestMessage(method, uri);
                if (payload is not null)
                {
                    retry.Content = JsonContent.Create(payload);
                }

                AttachAuthHeaders(retry);
                response = await Client.SendAsync(retry);
            }
        }

        if (!response.IsSuccessStatusCode)
        {
            throw await CreateExceptionAsync(response);
        }

        if (!expectPayload)
        {
            return default!;
        }

        var result = await response.Content.ReadFromJsonAsync<T>();
        return result is null ? throw new ApiException("Response payload was empty.") : result;
    }

    private async Task<T> SendAsync<T>(Func<Task<HttpResponseMessage>> operation, bool expectPayload = true)
    {
        var response = await operation();
        if (!response.IsSuccessStatusCode)
        {
            throw await CreateExceptionAsync(response);
        }

        if (!expectPayload)
        {
            return default!;
        }

        var result = await response.Content.ReadFromJsonAsync<T>();
        return result is null ? throw new ApiException("Response payload was empty.") : result;
    }

    private void AttachAuthHeaders(HttpRequestMessage request)
    {
        var session = authStateService.Session;
        if (session is not null && !string.IsNullOrWhiteSpace(session.AccessToken))
        {
            request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", session.AccessToken);
        }

        var workspaceId = workspaceStateService.ActiveWorkspaceId;
        var path = request.RequestUri is null
            ? string.Empty
            : request.RequestUri.IsAbsoluteUri
                ? request.RequestUri.AbsolutePath
                : request.RequestUri.OriginalString;

        if (workspaceId.HasValue && !path.Contains("/api/v1/auth", StringComparison.OrdinalIgnoreCase))
        {
            request.Headers.Add("X-Workspace-Id", workspaceId.Value.ToString());
        }
    }

    private async Task<ApiException> CreateExceptionAsync(HttpResponseMessage response)
    {
        ApiErrorResponse? payload = null;
        try
        {
            payload = await response.Content.ReadFromJsonAsync<ApiErrorResponse>();
        }
        catch
        {
            var body = await response.Content.ReadAsStringAsync();
            if (!string.IsNullOrWhiteSpace(body))
            {
                payload = new ApiErrorResponse
                {
                    Title = response.ReasonPhrase,
                    Detail = body
                };
            }
        }

        var exception = ApiException.FromResponse(payload);
        toastService.Error(exception.Message);
        return exception;
    }
}
