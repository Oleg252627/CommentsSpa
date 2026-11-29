using Attachments.Application.Interfaces;
using Attachments.Application.Models;
using Attachments.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Attachments.Infrastructure.Persistence.Repositories;

public sealed class AttachmentRepository(AttachmentsDbContext dbContext)
    : IAttachmentRepository
{
    public Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken) =>
        dbContext.Attachments.AnyAsync(attachment => attachment.Id == id, cancellationToken);

    public async Task SaveAsync(Attachment attachment, string? draftTokenHash, CancellationToken cancellationToken)
    {
        await using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);

        var inserted = await dbContext.Database.ExecuteSqlInterpolatedAsync($"""
                                                                             INSERT INTO attachments ("Id", "FileName", "ContentType", "Content", "CreatedAt")
                                                                             VALUES ({attachment.Id}, {attachment.FileName}, {attachment.ContentType},
                                                                                     {attachment.Content}, {attachment.CreatedAt})
                                                                             ON CONFLICT ("Id") DO NOTHING
                                                                             """, cancellationToken);

        if (inserted == 1 && draftTokenHash is not null)
        {
            dbContext.AttachmentDrafts.Add(new AttachmentDraft
            {
                AttachmentId = attachment.Id,
                TokenHash = draftTokenHash
            });

            await dbContext.SaveChangesAsync(cancellationToken);
        }

        await transaction.CommitAsync(cancellationToken);
    }

    public Task<Attachment?> GetAsync(Guid id, CancellationToken cancellationToken)
        => dbContext.Attachments
            .AsNoTracking()
            .SingleOrDefaultAsync(attachment => attachment.Id == id, cancellationToken);

    public async Task<bool> DeleteDraftAsync(Guid attachmentId, string tokenHash, CancellationToken cancellationToken)
    {
        await using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);

        var draftsDeleted = await dbContext.AttachmentDrafts
            .Where(draft =>
                draft.AttachmentId == attachmentId &&
                draft.TokenHash == tokenHash &&
                draft.ReservationId == null)
            .ExecuteDeleteAsync(cancellationToken);

        if (draftsDeleted == 0)
        {
            return false;
        }

        await dbContext.Attachments
            .Where(attachment => attachment.Id == attachmentId)
            .ExecuteDeleteAsync(cancellationToken);

        await transaction.CommitAsync(cancellationToken);

        return true;
    }

    public async Task<bool> ReserveDraftsAsync(Guid reservationId, IReadOnlyList<AttachmentDraftKey> drafts,
        CancellationToken cancellationToken)
    {
        await using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);

        foreach (var draft in drafts.OrderBy(item => item.AttachmentId))
        {
            var updated = await dbContext.AttachmentDrafts
                .Where(item =>
                    item.AttachmentId == draft.AttachmentId &&
                    item.TokenHash == draft.TokenHash &&
                    (item.ReservationId == null || item.ReservationId == reservationId))
                .ExecuteUpdateAsync(
                    setters => setters.SetProperty(
                        item => item.ReservationId, reservationId),
                    cancellationToken);

            if (updated != 1)
            {
                return false;
            }
        }

        await transaction.CommitAsync(cancellationToken);

        return true;
    }

    public async Task<IReadOnlyList<AttachmentMetadata>> GetMetadataAsync(Guid[] ids,
        CancellationToken cancellationToken)
    {
        return await dbContext.Attachments
            .AsNoTracking()
            .Where(attachment => ids.Contains(attachment.Id))
            .Select(attachment => new AttachmentMetadata(
                attachment.Id,
                attachment.FileName,
                attachment.ContentType))
            .ToListAsync(cancellationToken);
    }

    public async Task ConfirmDraftsAsync(Guid reservationId, CancellationToken cancellationToken)
    {
        await dbContext.AttachmentDrafts
            .Where(draft => draft.ReservationId == reservationId)
            .ExecuteDeleteAsync(cancellationToken);
    }

    public async Task ReleaseDraftsAsync(Guid reservationId, CancellationToken cancellationToken)
    {
        await dbContext.AttachmentDrafts
            .Where(draft => draft.ReservationId == reservationId)
            .ExecuteUpdateAsync(
                setters => setters.SetProperty(draft => draft.ReservationId, (Guid?)null), cancellationToken);
    }
}