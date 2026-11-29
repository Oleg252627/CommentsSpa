namespace Attachments.Application.Models;

public sealed record AttachmentUploadResult(Guid JobId, string DraftToken);