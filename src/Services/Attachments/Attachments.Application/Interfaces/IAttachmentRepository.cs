using Attachments.Application.Models;
using Attachments.Domain.Entities;

namespace Attachments.Application.Interfaces;

public interface IAttachmentRepository
{
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken);
    Task SaveAsync(Attachment attachment, string? draftTokenHash, CancellationToken cancellationToken);
    Task<Attachment?> GetAsync(Guid id, CancellationToken cancellationToken);
    Task<bool> DeleteDraftAsync(Guid attachmentId, string tokenHash, CancellationToken cancellationToken);

    Task<bool> ReserveDraftsAsync(Guid reservationId, IReadOnlyList<AttachmentDraftKey> drafts,
        CancellationToken cancellationToken);
    Task<IReadOnlyList<AttachmentMetadata>> GetMetadataAsync(Guid[] ids, CancellationToken cancellationToken);
    Task ConfirmDraftsAsync(Guid reservationId, CancellationToken cancellationToken);
    Task ReleaseDraftsAsync(Guid reservationId, CancellationToken cancellationToken);
}