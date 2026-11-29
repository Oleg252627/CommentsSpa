namespace Comments.Application.Captcha.Interfaces;

public interface ICaptchaStore
{
    Task SaveAsync(string id, string answer, TimeSpan lifetime);
    
    Task<string?> TakeAnswerAsync(string id);
}