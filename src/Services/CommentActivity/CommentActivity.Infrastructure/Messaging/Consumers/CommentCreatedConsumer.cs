using CommentActivity.Application.Services;
using Comments.Contracts.Events;
using MassTransit;
using Microsoft.Extensions.Logging;

namespace CommentActivity.Infrastructure.Messaging.Consumers;

public sealed class CommentCreatedConsumer(CommentCreatedHandler handler, ILogger<CommentCreatedConsumer> logger)
    : IConsumer<CommentCreated>
{
    public async Task Consume(ConsumeContext<CommentCreated> context)
    {
        var message = context.Message;

        await handler.HandleAsync(message, context.CancellationToken);

        logger.LogInformation("Handled CommentCreated. CommentId: {CommentId}, ParentId: {ParentId}", message.CommentId,
            message.ParentId);
    }
}