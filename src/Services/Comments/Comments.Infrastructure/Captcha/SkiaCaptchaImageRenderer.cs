using System.Security.Cryptography;
using Comments.Application.Captcha.Interfaces;
using SkiaSharp;

namespace Comments.Infrastructure.Captcha;

public sealed class SkiaCaptchaImageRenderer : ICaptchaImageRenderer
{
    public byte[] Render(string code)
    {
        using var surface = SKSurface.Create(new SKImageInfo(220, 72));
        var canvas = surface.Canvas;
        canvas.Clear(new SKColor(239, 247, 242));

        using var noise = new SKPaint
        {
            Color = new SKColor(156, 184, 171),
            StrokeWidth = 1,
            IsAntialias = true
        };

        for (var i = 0; i < 7; i++)
        {
            canvas.DrawLine(
                0, RandomNumberGenerator.GetInt32(72),
                220, RandomNumberGenerator.GetInt32(72), noise);
        }

        using var font = new SKFont(SKTypeface.Default, 30);
        using var ink = new SKPaint
        {
            Color = new SKColor(24, 48, 43),
            IsAntialias = true
        };

        for (var i = 0; i < code.Length; i++)
        {
            var x = 13 + i * 33;
            var y = 47 + RandomNumberGenerator.GetInt32(-5, 6);

            canvas.Save();
            canvas.RotateDegrees(RandomNumberGenerator.GetInt32(-14, 15), x + 9, y - 10);
            canvas.DrawText(code[i].ToString(), x, y, SKTextAlign.Left, font, ink);
            canvas.Restore();
        }

        using var image = surface.Snapshot();
        using var png = image.Encode(SKEncodedImageFormat.Png, 100);

        return png.ToArray();
    }
}