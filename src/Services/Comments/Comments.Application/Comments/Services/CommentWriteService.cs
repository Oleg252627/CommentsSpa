using System.ComponentModel.DataAnnotations;
using Comments.Application.Comments.Exceptions;
using Comments.Application.Comments.Interfaces;
using Comments.Application.Comments.Models;
using Comments.Domain.Entities;

namespace Comments.Application.Comments.Services;

public sealed class CommentWriteService(
    ICommentRepository repository,
    IAttachmentDraftClient attachmentDraftClient,
    IRootCommentsCache rootCommentsCache)
    : ICommentWriteService
{
    public async Task<CreatedCommentItem> CreateAsync(CreateCommentInput input, CancellationToken cancellationToken)
    {
        if (input.ParentId.HasValue && !await repository.ExistsAsync(input.ParentId.Value, cancellationToken))
        {
            throw new ValidationException("Parent comment was not found.");
        }

        var comment = new Comment
        {
            ParentId = input.ParentId,
            UserName = input.UserName,
            Email = input.Email,
            HomePage = input.HomePage,
            Text = input.Text
        };

        var drafts = (input.AttachmentDrafts ?? [])
            .DistinctBy(draft => draft.AttachmentId)
            .ToArray();

        Guid? attachmentReservationId = null;

        if (drafts.Length > 0)
        {
            var reservationId = Guid.NewGuid();

            if (!await attachmentDraftClient.ReserveAsync(reservationId, drafts, cancellationToken))
            {
                throw new ValidationException("One or more attachments are unavailable.");
            }

            attachmentReservationId = reservationId;
        }

        for (var position = 0; position < drafts.Length; position++)
        {
            comment.Attachments.Add(new CommentAttachment
            {
                AttachmentId = drafts[position].AttachmentId,
                Position = position
            });
        }

        try
        {
            await repository.AddAsync(comment, input.OriginConnectionId, attachmentReservationId, cancellationToken);
        }
        catch (CommentSaveRolledBackException saveError) when (attachmentReservationId is Guid reservationId)
        {
            using var releaseTimeout = new CancellationTokenSource(TimeSpan.FromSeconds(5));

            try
            {
                await attachmentDraftClient.ReleaseAsync(reservationId, releaseTimeout.Token);
            }
            catch (Exception releaseError)
            {
                throw new AggregateException("The comment was rolled back, but releasing its attachments failed.",
                    saveError, releaseError);
            }

            throw;
        }

        if (comment.ParentId is null)
        {
            await rootCommentsCache.InvalidateAsync();
        }

        return new CreatedCommentItem(
            comment.Id,
            comment.ParentId,
            comment.UserName,
            comment.Email,
            comment.CreatedAt,
            comment.Text,
            comment.Attachments
                .OrderBy(link => link.Position)
                .Select(link => link.AttachmentId)
                .ToArray());
    }
}