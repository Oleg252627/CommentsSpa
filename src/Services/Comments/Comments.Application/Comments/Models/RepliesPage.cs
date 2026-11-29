namespace Comments.Application.Comments.Models;

public sealed record RepliesPage(
    IReadOnlyList<ReplyCommentItem> Items,
    bool HasNextPage);