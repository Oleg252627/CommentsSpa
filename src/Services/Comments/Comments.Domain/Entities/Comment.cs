using Comments.Domain.Common;

namespace Comments.Domain.Entities;

public sealed class Comment : BaseEntity
{
    public long? ParentId { get; init; }

    public required string UserName { get; init; }

    public required string Email { get; init; }

    public string? HomePage { get; init; }

    public required string Text { get; init; }
    
    public ICollection<CommentAttachment> Attachments { get; } = new List<CommentAttachment>();
}