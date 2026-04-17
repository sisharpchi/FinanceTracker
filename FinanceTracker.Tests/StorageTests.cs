using FinanceTracker.Infrastructure.Storage;

namespace FinanceTracker.Tests;

public sealed class StorageTests
{
    [Fact]
    public void AttachmentStorageService_CreatesWorkspaceScopedStorageKey()
    {
        var workspaceId = Guid.Parse("22222222-2222-2222-2222-222222222222");
        var service = new AttachmentStorageService();

        var result = service.CreateUploadLink(workspaceId, "receipt.pdf");

        Assert.Contains(workspaceId.ToString(), result.StorageKey);
        Assert.Contains("receipt.pdf", result.StorageKey);
        Assert.Equal($"/uploads/{result.StorageKey}", result.UploadUrl);
    }
}
