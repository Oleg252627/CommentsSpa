namespace Comments.Application.Captcha.Interfaces;

public interface ICaptchaImageRenderer
{
    byte[] Render(string code);
}