using Attachments.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Attachments.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IAttachmentUploadService, AttachmentUploadService>();
        services.AddScoped<IAttachmentProcessingService, AttachmentProcessingService>();

        return services;
    }
}