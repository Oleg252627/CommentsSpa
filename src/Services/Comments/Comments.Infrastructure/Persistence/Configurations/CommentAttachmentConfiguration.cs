using Comments.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Comments.Infrastructure.Persistence.Configurations;

public sealed class CommentAttachmentConfiguration : IEntityTypeConfiguration<CommentAttachment>
{
    public void Configure(EntityTypeBuilder<CommentAttachment> builder)
    {
        builder.ToTable("comment_attachments");

        builder.HasKey(link => new { link.CommentId, link.AttachmentId });

        builder.HasOne<Comment>()
            .WithMany(comment => comment.Attachments)
            .HasForeignKey(link => link.CommentId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}