namespace Attachments.Contracts.Requests;

public sealed record DraftRequestItem(
    Guid AttachmentId,
    string? DraftToken);