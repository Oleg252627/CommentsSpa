namespace Comments.Application.Comments.Models;

public sealed record RootCommentsPage(
    IReadOnlyList<RootCommentItem> Items,
    bool HasNextPage);