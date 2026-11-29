using Attachments.Application.Interfaces;
using Attachments.Contracts.Commands;
using MassTransit;

namespace Attachments.Infrastructure.Messaging;

public sealed class RabbitMqAttachmentJobQueue(ISendEndpointProvider endpoints) : IAttachmentJobQueue
{
    public async Task EnqueueAsync(Guid jobId, string fileName, string draftTokenHash, CancellationToken cancellationToken)
    {
        var endpoint = await endpoints.GetSendEndpoint(new Uri("queue:process-attachments"));

        await endpoint.Send(new ProcessAttachment(jobId, fileName, draftTokenHash), cancellationToken);
    }
}