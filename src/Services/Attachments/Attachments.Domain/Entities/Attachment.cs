namespace Attachments.Domain.Entities;

public sealed class Attachment
{
    public Guid Id { get; init; }
    public required string FileName { get; init; }
    public required string ContentType { get; init; }
    public required byte[] Content { get; init; }
    public DateTimeOffset CreatedAt { get; init; } = DateTimeOffset.UtcNow;
    public AttachmentDraft? Draft { get; private set; }
}