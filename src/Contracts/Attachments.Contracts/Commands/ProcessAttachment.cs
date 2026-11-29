namespace Attachments.Contracts.Commands;

public sealed record ProcessAttachment(Guid JobId, string FileName, string? DraftTokenHash = null);