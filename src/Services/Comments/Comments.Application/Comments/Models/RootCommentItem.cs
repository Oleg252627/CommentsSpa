namespace Comments.Application.Comments.Models;

public sealed record RootCommentItem(
    long Id,
    string UserName,
    string Email,
    DateTimeOffset CreatedAt,
    string Text,
    IReadOnlyList<Guid> AttachmentIds);