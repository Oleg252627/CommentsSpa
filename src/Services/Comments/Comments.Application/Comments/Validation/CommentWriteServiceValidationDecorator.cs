using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;
using Comments.Application.Captcha.Services;
using Comments.Application.Comments.Models;
using Comments.Application.Comments.Services;

namespace Comments.Application.Comments.Validation;

public sealed class CommentWriteServiceValidationDecorator(
    ICommentWriteService inner,
    ICaptchaService captchaService,
    CommentTextValidator textValidator)
    : ICommentWriteService
{
    public async Task<CreatedCommentItem> CreateAsync(CreateCommentInput input, CancellationToken cancellationToken)
    {
        var homePage = input.HomePage?.Trim();

        var normalized = input with
        {
            UserName = input.UserName.Trim(),
            Email = input.Email.Trim(),
            Text = input.Text.Trim(),
            HomePage = string.IsNullOrEmpty(homePage) ? null : homePage
        };

        Validate(normalized);
        
        normalized = normalized with
        {
            Text = textValidator.ValidateAndNormalize(normalized.Text)
        };

        if (!await captchaService.VerifyAsync(normalized.CaptchaId, normalized.CaptchaAnswer))
        {
            throw new ValidationException("CAPTCHA is invalid or expired. Request a new image.");
        }

        return await inner.CreateAsync(normalized, cancellationToken);
    }

    private static void Validate(CreateCommentInput input)
    {
        if (!Regex.IsMatch(input.UserName, @"\A[A-Za-z0-9]+\z"))
        {
            throw new ValidationException("User Name must contain only Latin letters and digits.");
        }

        if (!new EmailAddressAttribute().IsValid(input.Email))
        {
            throw new ValidationException("Enter a valid email address.");
        }

        if (input.HomePage is not null && (!Uri.TryCreate(input.HomePage, UriKind.Absolute, out var uri) ||
                                           (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps)))
        {
            throw new ValidationException("Enter an HTTP or HTTPS home page URL.");
        }
    }
}