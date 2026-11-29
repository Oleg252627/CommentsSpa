namespace Attachments.Contracts.Requests;

public sealed record ReserveDraftsRequest(
    Guid ReservationId,
    IReadOnlyList<DraftRequestItem> Drafts);