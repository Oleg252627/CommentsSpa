using System.Text.Json;
using Attachments.Application.Interfaces;
using Attachments.Application.Models;
using StackExchange.Redis;

namespace Attachments.Infrastructure.Storage;

public sealed class RedisAttachmentJobStatusStore(IConnectionMultiplexer redis) : IAttachmentJobStatusStore
{
    private static readonly TimeSpan Lifetime = TimeSpan.FromHours(24);

    public async Task SetAsync(Guid jobId, AttachmentJobStatus status)
    {
        await redis.GetDatabase()
            .StringSetAsync($"attachment-job:{jobId:N}", JsonSerializer.Serialize(status), Lifetime);
    }

    public async Task<AttachmentJobStatus?> GetAsync(Guid jobId)
    {
        var value = await redis.GetDatabase().StringGetAsync($"attachment-job:{jobId:N}");

        return value.IsNull
            ? null
            : JsonSerializer.Deserialize<AttachmentJobStatus>(value.ToString());
    }
}