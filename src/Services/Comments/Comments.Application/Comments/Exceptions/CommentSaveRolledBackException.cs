namespace Comments.Application.Comments.Exceptions;

public sealed class CommentSaveRolledBackException(Exception innerException)
    : Exception("The comment transaction was rolled back.", innerException)
{
}