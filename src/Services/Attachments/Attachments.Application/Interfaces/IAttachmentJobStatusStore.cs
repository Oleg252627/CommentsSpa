using Attachments.Application.Models;

namespace Attachments.Application.Interfaces;

public interface IAttachmentJobStatusStore
{
    Task SetAsync(Guid jobId, AttachmentJobStatus status);
    Task<AttachmentJobStatus?> GetAsync(Guid jobId);
}