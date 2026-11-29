using Attachments.Application.Services;
using Attachments.Contracts.Commands;
using MassTransit;

namespace Attachments.Infrastructure.Messaging.Consumers;

public sealed class ProcessAttachmentConsumer(IAttachmentProcessingService service) : IConsumer<ProcessAttachment>
{
    public Task Consume(ConsumeContext<ProcessAttachment> context) =>
        service.ProcessAsync(context.Message.JobId, context.Message.FileName, context.Message.DraftTokenHash,
            context.CancellationToken);
}