using System.ComponentModel.DataAnnotations;
using Comments.Application.Comments.Models;
using Comments.Application.Comments.Services;

namespace Comments.Api.GraphQL;

public sealed class CommentMutations
{
    public async Task<CreatedCommentItem> CreateCommentAsync(
        CreateCommentInput input,
        [Service] ICommentWriteService service,
        CancellationToken cancellationToken)
    {
        try
        {
            return await service.CreateAsync(input, cancellationToken);
        }
        catch (ValidationException exception)
        {
            throw new GraphQLException(
                ErrorBuilder.New()
                    .SetMessage(exception.Message)
                    .SetCode("VALIDATION_ERROR")
                    .Build());
        }
    }
}