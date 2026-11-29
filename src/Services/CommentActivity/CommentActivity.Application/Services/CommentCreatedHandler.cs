using CommentActivity.Application.Interfaces;
using Comments.Contracts.Events;

namespace CommentActivity.Application.Services;

public sealed class CommentCreatedHandler(ICommentNotifier notifier)
{
    public Task HandleAsync(CommentCreated message, CancellationToken cancellationToken)
        => notifier.NotifyCreatedAsync(message, cancellationToken);
}