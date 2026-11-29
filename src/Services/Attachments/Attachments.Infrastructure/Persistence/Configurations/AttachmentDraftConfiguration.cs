using Attachments.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Attachments.Infrastructure.Persistence.Configurations;

public sealed class AttachmentDraftConfiguration : IEntityTypeConfiguration<AttachmentDraft>
{
    public void Configure(EntityTypeBuilder<AttachmentDraft> builder)
    {
        builder.ToTable("attachment_drafts");

        builder.HasKey(draft => draft.AttachmentId);

        builder.Property(draft => draft.AttachmentId)
            .ValueGeneratedNever();

        builder.Property(draft => draft.TokenHash)
            .IsRequired();

        builder.HasOne<Attachment>()
            .WithOne(attachment => attachment.Draft)
            .HasForeignKey<AttachmentDraft>(draft => draft.AttachmentId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}