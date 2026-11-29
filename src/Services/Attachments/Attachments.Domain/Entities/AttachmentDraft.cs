namespace Attachments.Domain.Entities;

public sealed class AttachmentDraft
{
    public Guid AttachmentId { get; init; }
    public required string TokenHash { get; init; }
    public Guid? ReservationId { get; private set; }
}