namespace FinanceTracker.Application.Features.Attachments;

public sealed record CreateAttachmentRequest(Guid? TransactionId, string FileName, string ContentType, long SizeInBytes);
public sealed record AttachmentUploadLinkResponse(Guid AttachmentId, string StorageKey, string UploadUrl);
public sealed record AttachmentResponse(Guid Id, Guid? TransactionId, string FileName, string ContentType, string StorageKey, long SizeInBytes);
