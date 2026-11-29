using Attachments.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Attachments.Infrastructure.Persistence;

public sealed class AttachmentsDbContext(DbContextOptions<AttachmentsDbContext> options) : DbContext(options)
{
    public DbSet<Attachment> Attachments => Set<Attachment>();
    public DbSet<AttachmentDraft> AttachmentDrafts => Set<AttachmentDraft>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AttachmentsDbContext).Assembly);
    }
}