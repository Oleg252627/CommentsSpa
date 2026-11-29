using Comments.Application.Comments.Models;

namespace Comments.Application.Comments.Interfaces;

public interface IRootCommentsCache
{
    Task<RootCommentsCacheSnapshot?> GetAsync(int page, CommentSort sort);
    Task SetAsync(int page, CommentSort sort, string version, RootCommentsPage result);
    Task InvalidateAsync();
}