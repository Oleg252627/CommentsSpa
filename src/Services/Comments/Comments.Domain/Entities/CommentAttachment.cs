namespace Comments.Domain.Entities;

public sealed class CommentAttachment
{
    public long CommentId { get; private set; }
    public Guid AttachmentId { get; init; }
    public int Position { get; init; }
}