using CommentActivity.Api.Hubs;
using CommentActivity.Application.Interfaces;
using Comments.Contracts.Events;
using Microsoft.AspNetCore.SignalR;

namespace CommentActivity.Api.Notifications;

public sealed class SignalRCommentNotifier(IHubContext<CommentsHub> hub) : ICommentNotifier
{
    public Task NotifyCreatedAsync(CommentCreated message, CancellationToken cancellationToken)
    {
        var originConnectionId = message.OriginConnectionId;

        var recipients = string.IsNullOrWhiteSpace(originConnectionId)
            ? hub.Clients.All
            : hub.Clients.AllExcept([originConnectionId]);

        return recipients.SendAsync("CommentCreated", new { message.CommentId, message.ParentId, message.CreatedAt },
            cancellationToken);
    }
}