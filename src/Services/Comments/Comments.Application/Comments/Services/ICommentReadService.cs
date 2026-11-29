using Comments.Application.Comments.Models;

namespace Comments.Application.Comments.Services;

public interface ICommentReadService
{
    Task<RootCommentsPage> GetRootCommentsAsync(int page, CancellationToken cancellationToken,
        CommentSort sort = CommentSort.CreatedAtDescending);

    Task<RepliesPage> GetRepliesAsync(long parentId, int page, CancellationToken cancellationToken);
}