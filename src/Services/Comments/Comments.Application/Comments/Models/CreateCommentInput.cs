namespace Comments.Application.Comments.Models;

public sealed record CreateCommentInput(
    string UserName,
    string Email,
    string Text,
    string? HomePage,
    long? ParentId = null,
    string? OriginConnectionId = null,
    string? CaptchaId = null,
    string? CaptchaAnswer = null,
    CommentAttachmentInput[]? AttachmentDrafts = null);