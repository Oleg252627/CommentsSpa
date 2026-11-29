namespace Attachments.Application.Models;

public sealed record AttachmentJobStatus(
    string Status,
    string? Stage = null,
    int CompletedSteps = 0,
    int? TotalSteps = null,
    Guid? AttachmentId = null,
    string? Error = null);