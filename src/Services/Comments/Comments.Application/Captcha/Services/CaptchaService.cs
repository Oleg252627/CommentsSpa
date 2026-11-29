using System.Security.Cryptography;
using Comments.Application.Captcha.Interfaces;
using Comments.Application.Captcha.Models;

namespace Comments.Application.Captcha.Services;

public sealed class CaptchaService(ICaptchaStore store, ICaptchaImageRenderer renderer) : ICaptchaService
{
    private const string Alphabet = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";

    public async Task<CaptchaChallenge> CreateAsync()
    {
        var code = new string(RandomNumberGenerator.GetItems(Alphabet.AsSpan(), 6));
        var id = Guid.NewGuid().ToString("N");
        var png = renderer.Render(code);

        await store.SaveAsync(id, code, TimeSpan.FromMinutes(5));

        return new CaptchaChallenge(
            id,
            "data:image/png;base64," + Convert.ToBase64String(png));
    }

    public async Task<bool> VerifyAsync(string? captchaId, string? captchaAnswer)
    {
        if (string.IsNullOrWhiteSpace(captchaAnswer) || !Guid.TryParseExact(captchaId, "N", out var id))
        {
            return false;
        }

        var expected = await store.TakeAnswerAsync(id.ToString("N"));

        return expected is not null &&
               string.Equals(expected, captchaAnswer.Trim(), StringComparison.OrdinalIgnoreCase);
    }
}