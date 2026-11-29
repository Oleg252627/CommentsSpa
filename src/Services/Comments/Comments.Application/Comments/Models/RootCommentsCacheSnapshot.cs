namespace Comments.Application.Comments.Models;

public sealed record RootCommentsCacheSnapshot(string Version, RootCommentsPage? Page);
