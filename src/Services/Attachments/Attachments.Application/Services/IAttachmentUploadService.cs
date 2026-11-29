using Attachments.Application.Models;

namespace Attachments.Application.Services;

public interface IAttachmentUploadService
{
    Task<AttachmentUploadResult> UploadAsync(Stream source, string fileName, CancellationToken cancellationToken);
}