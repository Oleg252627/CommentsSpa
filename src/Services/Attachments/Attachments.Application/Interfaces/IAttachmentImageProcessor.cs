using Attachments.Application.Models;

namespace Attachments.Application.Interfaces;

public interface IAttachmentImageProcessor
{
    Task<ProcessedImage> ProcessAsync(Stream source, int maxWidth, int maxHeight,
        Func<string, int, Task> reportProgress, CancellationToken cancellationToken);
}