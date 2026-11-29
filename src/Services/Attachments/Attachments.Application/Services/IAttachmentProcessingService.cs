namespace Attachments.Application.Services;

public interface IAttachmentProcessingService
{
    Task ProcessAsync(Guid jobId, string fileName, string? draftTokenHash, CancellationToken cancellationToken);
}