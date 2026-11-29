using System.ComponentModel.DataAnnotations;
using Comments.Application.Comments.Models;
using Comments.Application.Comments.Services;
using Comments.Application.Comments.Validation;
using HotChocolate;

namespace Comments.Api.GraphQL;

public sealed class CommentQueries
{
    public Task<RootCommentsPage> GetRootCommentsAsync([Service] ICommentReadService commentReadService,
        CancellationToken cancellationToken, int page = 1, CommentSort sort = CommentSort.CreatedAtDescending)
    => commentReadService.GetRootCommentsAsync(
        page,
        cancellationToken,
        sort);

    public Task<RepliesPage> GetRepliesAsync(long parentId, [Service] ICommentReadService commentReadService,
        CancellationToken cancellationToken, int page = 1)
    => commentReadService.GetRepliesAsync(
        parentId,
        page,
        cancellationToken);
    
    public string PreviewComment(string text, [Service] CommentTextValidator validator)
    {
        try
        {
            return validator.ValidateAndNormalize(text);
        }
        catch (ValidationException exception)
        {
            throw new GraphQLException(ErrorBuilder.New()
                    .SetMessage(exception.Message)
                    .SetCode("VALIDATION_ERROR")
                    .Build());
        }
    }
}