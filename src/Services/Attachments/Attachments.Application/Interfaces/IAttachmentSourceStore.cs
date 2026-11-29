using Attachments.Application.Models;

namespace Attachments.Application.Interfaces;

public interface IAttachmentSourceStore
{
    Task SaveAsync(Guid jobId, Stream source, CancellationToken cancellationToken);
    Stream OpenRead(Guid jobId);
    void Delete(Guid jobId);
}