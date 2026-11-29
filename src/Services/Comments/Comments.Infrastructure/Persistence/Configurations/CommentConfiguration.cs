using Comments.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Comments.Infrastructure.Persistence.Configurations;

public sealed class CommentConfiguration : IEntityTypeConfiguration<Comment>
{
    public void Configure(EntityTypeBuilder<Comment> builder)
    {
        builder.ToTable("comments");

        builder.HasKey(comment => comment.Id);

        builder.HasOne<Comment>()
            .WithMany()
            .HasForeignKey(comment => comment.ParentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(comment => new
        {
            comment.ParentId,
            comment.CreatedAt,
            comment.Id
        });
        
        builder.HasIndex(comment => new { comment.Email, comment.Id })
            .HasDatabaseName("ix_comments_roots_email_id")
            .HasFilter("\"ParentId\" IS NULL");

        builder.HasIndex(comment => new { comment.UserName, comment.Id })
            .HasDatabaseName("ix_comments_roots_username_id")
            .HasFilter("\"ParentId\" IS NULL");
        
        builder.HasIndex(comment => new { comment.CreatedAt, comment.Id })
            .HasDatabaseName("ix_comments_roots_created_at_id")
            .HasFilter("\"ParentId\" IS NULL");
    }
}