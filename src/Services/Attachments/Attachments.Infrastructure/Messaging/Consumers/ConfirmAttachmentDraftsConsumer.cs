using Attachments.Application.Interfaces;
using Comments.Contracts.Events;
using MassTransit;

namespace Attachments.Infrastructure.Messaging.Consumers;

public sealed class ConfirmAttachmentDraftsConsumer(IAttachmentRepository repository) : IConsumer<CommentCreated>
{
    public Task Consume(ConsumeContext<CommentCreated> context)
    {
        if (context.Message.AttachmentReservationId is not Guid reservationId)
        {
            return Task.CompletedTask;
        }

        return repository.ConfirmDraftsAsync(reservationId, context.CancellationToken);
    }
}