using System.Text.Json;
using Comments.Application.Comments.Interfaces;
using Comments.Application.Comments.Models;
using Microsoft.Extensions.Logging;
using StackExchange.Redis;

namespace Comments.Infrastructure.Caching;

public sealed class RedisRootCommentsCache(IConnectionMultiplexer redis, ILogger<RedisRootCommentsCache> logger)
    : IRootCommentsCache
{
    private const string VersionKey = "comments:roots:version";
    private static readonly TimeSpan CacheLifetime = TimeSpan.FromSeconds(30);

    public async Task<RootCommentsCacheSnapshot?> GetAsync(int page, CommentSort sort)
    {
        try
        {
            var database = redis.GetDatabase();
            var versionValue = await database.StringGetAsync(VersionKey);

            if (versionValue.IsNull)
            {
                await database.StringSetAsync(VersionKey, Guid.NewGuid().ToString("N"), when: When.NotExists);
                versionValue = await database.StringGetAsync(VersionKey);
            }

            if (versionValue.IsNull)
            {
                throw new InvalidOperationException("Could not initialize the root comments cache version.");
            }

            var version = versionValue.ToString();
            var cachedValue = await database.StringGetAsync(GetCacheKey(page, sort, version));
            var cachedPage = cachedValue.IsNull
                ? null
                : JsonSerializer.Deserialize<RootCommentsPage>(cachedValue.ToString());

            return new RootCommentsCacheSnapshot(version, cachedPage);
        }
        catch (RedisException exception)
        {
            logger.LogWarning(exception, "Could not read root comments from Redis. Reading from PostgreSQL.");
            return null;
        }
    }

    public async Task SetAsync(int page, CommentSort sort, string version, RootCommentsPage result)
    {
        try
        {
            var value = JsonSerializer.Serialize(result);
            await redis.GetDatabase().StringSetAsync(
                GetCacheKey(page, sort, version),
                value,
                CacheLifetime);
        }
        catch (RedisException exception)
        {
            logger.LogWarning(exception, "Could not cache root comments page {Page} in Redis.", page);
        }
    }

    public async Task InvalidateAsync()
    {
        try
        {
            await redis.GetDatabase().StringSetAsync(VersionKey, Guid.NewGuid().ToString("N"));
        }
        catch (RedisException exception)
        {
            logger.LogWarning(exception,
                "Could not invalidate cached root comments. Existing entries expire after {CacheLifetime}.",
                CacheLifetime);
        }
    }

    private static string GetCacheKey(int page, CommentSort sort, string version)
        => $"comments:roots:{version}:{sort}:{page}";
}