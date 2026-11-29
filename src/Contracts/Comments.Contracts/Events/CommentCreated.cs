namespace Comments.Contracts.Events;

public sealed record CommentCreated(
    long CommentId,
    long? ParentId,
    DateTimeOffset CreatedAt,
    string? OriginConnectionId = null,
    Guid? AttachmentReservationId = null);