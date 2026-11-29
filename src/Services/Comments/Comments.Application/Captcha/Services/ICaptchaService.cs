using Comments.Application.Captcha.Models;

namespace Comments.Application.Captcha.Services;

public interface ICaptchaService
{
    Task<CaptchaChallenge> CreateAsync();
    Task<bool> VerifyAsync(string? captchaId, string? captchaAnswer);
}