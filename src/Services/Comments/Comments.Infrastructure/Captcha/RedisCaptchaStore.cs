using Comments.Application.Captcha.Interfaces;
using StackExchange.Redis;

namespace Comments.Infrastructure.Captcha;

public sealed class RedisCaptchaStore(IConnectionMultiplexer redis) : ICaptchaStore
{
    public async Task SaveAsync(string id, string answer, TimeSpan lifetime)
    {
        await redis.GetDatabase().StringSetAsync($"captcha:{id}", answer, lifetime);
    }
    
    public async Task<string?> TakeAnswerAsync(string id)
    {
        var answer = await redis.GetDatabase().StringGetDeleteAsync($"captcha:{id}");

        return answer.IsNull ? null : answer.ToString();
    }
}