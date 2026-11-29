using Comments.Contracts.Events;

namespace CommentActivity.Application.Interfaces;

public interface ICommentNotifier
{
    Task NotifyCreatedAsync(CommentCreated message, CancellationToken cancellationToken);
}