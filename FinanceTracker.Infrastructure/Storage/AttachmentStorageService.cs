namespace FinanceTracker.Infrastructure.Storage;

public sealed class AttachmentStorageService
{
    public (string StorageKey, string UploadUrl) CreateUploadLink(Guid workspaceId, string fileName)
    {
        var safeFileName = fileName.Replace(" ", "-", StringComparison.OrdinalIgnoreCase);
        var storageKey = $"workspace-{workspaceId}/attachments/{Guid.NewGuid()}-{safeFileName}";
        return (storageKey, $"/uploads/{storageKey}");
    }
}
