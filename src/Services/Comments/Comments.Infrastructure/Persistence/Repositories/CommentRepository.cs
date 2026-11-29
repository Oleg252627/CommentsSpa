using Comments.Application.Comments.Exceptions;
using Comments.Application.Comments.Interfaces;
using Comments.Application.Comments.Models;
using Comments.Contracts.Events;
using Comments.Domain.Entities;
using MassTransit;
using Microsoft.EntityFrameworkCore;

namespace Comments.Infrastructure.Persistence.Repositories;

public sealed class CommentRepository(CommentsDbContext dbContext, IPublishEndpoint publishEndpoint)
    : ICommentRepository
{
    public async Task<IReadOnlyList<RootCommentItem>> GetRootCommentsAsync(int offset,int limit,CommentSort sort,CancellationToken cancellationToken)
    {
        var comments = dbContext.Comments.AsNoTracking();

        var roots = comments.Where(comment => comment.ParentId == null);

        var pageIds = ApplySorting(roots, sort)
            .Skip(offset)
            .Take(limit)
            .Select(comment => comment.Id);

        var page = from comment in comments
            join id in pageIds on comment.Id equals id
            select comment;

        return await ApplySorting(page, sort)
            .Select(comment => new RootCommentItem(
                comment.Id,
                comment.UserName,
                comment.Email,
                comment.CreatedAt,
                comment.Text,
                comment.Attachments
                    .OrderBy(link => link.Position)
                    .Select(link => link.AttachmentId)
                    .ToArray()))
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(Comment comment, string? originConnectionId, Guid? attachmentReservationId,
        CancellationToken cancellationToken)
    {
        await using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);

        try
        {
            dbContext.Comments.Add(comment);
            await dbContext.SaveChangesAsync(cancellationToken);

            await publishEndpoint.Publish(
                new CommentCreated(
                    comment.Id,
                    comment.ParentId,
                    comment.CreatedAt,
                    originConnectionId,
                    attachmentReservationId),
                cancellationToken);

            await dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (Exception exception)
        {
            await transaction.RollbackAsync(CancellationToken.None);
            throw new CommentSaveRolledBackException(exception);
        }

        await transaction.CommitAsync(cancellationToken);
    }

    public Task<bool> ExistsAsync(long id, CancellationToken cancellationToken)
        => dbContext.Comments.AnyAsync(comment => comment.Id == id, cancellationToken);

    public async Task<IReadOnlyList<ReplyCommentItem>> GetRepliesAsync(long parentId, int offset, int limit,
        CancellationToken cancellationToken)
        => await dbContext.Comments
            .AsNoTracking()
            .Where(comment => comment.ParentId == parentId)
            .OrderBy(comment => comment.CreatedAt)
            .ThenBy(comment => comment.Id)
            .Skip(offset)
            .Take(limit)
            .Select(comment => new ReplyCommentItem(
                comment.Id,
                comment.UserName,
                comment.Email,
                comment.CreatedAt,
                comment.Text,
                comment.Attachments
                    .OrderBy(link => link.Position)
                    .Select(link => link.AttachmentId)
                    .ToArray()))
            .ToListAsync(cancellationToken);

    private static IOrderedQueryable<Comment> ApplySorting(IQueryable<Comment> query, CommentSort sort)
    {
        return sort switch
        {
            CommentSort.EmailAscending => query
                .OrderBy(comment => comment.Email)
                .ThenBy(comment => comment.Id),

            CommentSort.EmailDescending => query
                .OrderByDescending(comment => comment.Email)
                .ThenByDescending(comment => comment.Id),

            CommentSort.UserNameAscending => query
                .OrderBy(comment => comment.UserName)
                .ThenBy(comment => comment.Id),

            CommentSort.UserNameDescending => query
                .OrderByDescending(comment => comment.UserName)
                .ThenByDescending(comment => comment.Id),

            CommentSort.CreatedAtAscending => query
                .OrderBy(comment => comment.CreatedAt)
                .ThenBy(comment => comment.Id),

            CommentSort.CreatedAtDescending => query
                .OrderByDescending(comment => comment.CreatedAt)
                .ThenByDescending(comment => comment.Id),

            _ => throw new ArgumentOutOfRangeException(nameof(sort), sort, null)
        };
    }
}