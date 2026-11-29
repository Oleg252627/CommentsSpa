using Comments.Application.Comments.Models;

namespace Comments.Application.Comments.Interfaces;

public interface IAttachmentDraftClient
{
    Task<bool> ReserveAsync(Guid reservationId, IReadOnlyList<CommentAttachmentInput> drafts,
        CancellationToken cancellationToken);
    
    Task ReleaseAsync(Guid reservationId, CancellationToken cancellationToken);
}