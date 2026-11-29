using Comments.Application.Captcha.Services;

namespace Comments.Api.Endpoints;

public static class CaptchaEndpoints
{
    public static void MapCaptchaEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapPost("/api/captcha", async (ICaptchaService captchaService, HttpContext httpContext) =>
        {
            httpContext.Response.Headers.CacheControl = "no-store";

            var challenge = await captchaService.CreateAsync();
            
            return TypedResults.Ok(challenge);
        });
    }
}