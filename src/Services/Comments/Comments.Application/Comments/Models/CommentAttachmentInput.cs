namespace Comments.Application.Comments.Models;

public sealed record CommentAttachmentInput(Guid AttachmentId, string DraftToken);