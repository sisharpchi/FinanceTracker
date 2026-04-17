namespace FinanceTracker.Web.Services;

public sealed class ToastService
{
    public event Action? Changed;
    public List<ToastMessage> Messages { get; } = [];

    public void Success(string message) => Add("success", message);
    public void Error(string message) => Add("danger", message);
    public void Info(string message) => Add("secondary", message);

    public void Remove(Guid id)
    {
        var item = Messages.FirstOrDefault(x => x.Id == id);
        if (item is null)
        {
            return;
        }

        Messages.Remove(item);
        Changed?.Invoke();
    }

    private void Add(string level, string message)
    {
        Messages.Add(new ToastMessage(Guid.NewGuid(), level, message));
        Changed?.Invoke();
    }
}

public sealed record ToastMessage(Guid Id, string Level, string Message);
