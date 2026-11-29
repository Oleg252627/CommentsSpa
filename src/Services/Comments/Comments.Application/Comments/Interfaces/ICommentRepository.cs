using Comments.Application.Comments.Models;
using Comments.Domain.Entities;

namespace Comments.Application.Comments.Interfaces;

public interface ICommentRepository
{
    Task<IReadOnlyList<RootCommentItem>> GetRootCommentsAsync(int offset, int limit, CommentSort sort,
        CancellationToken cancellationToken);

    Task AddAsync(Comment comment, string? originConnectionId, Guid? attachmentReservationId, CancellationToken cancellationToken);

    Task<bool> ExistsAsync(long id, CancellationToken cancellationToken);

    Task<IReadOnlyList<ReplyCommentItem>> GetRepliesAsync(long parentId, int offset, int limit,
        CancellationToken cancellationToken);
}