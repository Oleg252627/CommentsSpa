namespace Attachments.Application.Models;

public sealed record AttachmentMetadata(
    Guid Id,
    string FileName,
    string ContentType);