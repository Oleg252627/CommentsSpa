using Comments.Application.Captcha.Services;
using Comments.Application.Comments.Services;
using Comments.Application.Comments.Validation;
using Microsoft.Extensions.DependencyInjection;

namespace Comments.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<ICommentReadService, CommentReadService>();
        services.AddScoped<CommentWriteService>();
        services.AddScoped<ICaptchaService, CaptchaService>();
        services.AddSingleton<CommentTextValidator>();

        services.AddScoped<ICommentWriteService>(provider =>
            new CommentWriteServiceValidationDecorator(
                provider.GetRequiredService<CommentWriteService>(),
                provider.GetRequiredService<ICaptchaService>(),
                provider.GetRequiredService<CommentTextValidator>()));

        return services;
    }
}