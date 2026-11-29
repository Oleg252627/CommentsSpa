namespace Comments.Domain.Common;

public abstract class BaseEntity
{
    public long Id { get; private set; }
    public DateTimeOffset CreatedAt { get; init; } = DateTimeOffset.UtcNow;
}