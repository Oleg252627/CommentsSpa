using Comments.Application.Comments.Models;

namespace Comments.Application.Comments.Services;

public interface ICommentWriteService
{
    Task<CreatedCommentItem> CreateAsync(CreateCommentInput input, CancellationToken cancellationToken);
}