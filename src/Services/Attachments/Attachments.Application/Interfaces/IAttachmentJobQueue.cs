namespace Attachments.Application.Interfaces;

public interface IAttachmentJobQueue
{
    Task EnqueueAsync(Guid jobId, string fileName, string draftTokenHash, CancellationToken cancellationToken);
}