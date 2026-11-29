namespace Comments.Application.Comments.Models;

public sealed record CreatedCommentItem(
    long Id,
    long? ParentId,
    string UserName,
    string Email,
    DateTimeOffset CreatedAt,
    string Text,
    IReadOnlyList<Guid> AttachmentIds);