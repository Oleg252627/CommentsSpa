using Attachments.Application.Interfaces;
using Attachments.Infrastructure.Imaging;
using Attachments.Infrastructure.Messaging;
using Attachments.Infrastructure.Messaging.Consumers;
using Attachments.Infrastructure.Persistence;
using Attachments.Infrastructure.Persistence.Repositories;
using Attachments.Infrastructure.Storage;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StackExchange.Redis;

namespace Attachments.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var attachmentsConnectionString = configuration.GetConnectionString("Attachments")
                                          ?? throw new InvalidOperationException(
                                              "Connection string 'Attachments' is missing.");

        services.AddDbContext<AttachmentsDbContext>(options => options.UseNpgsql(attachmentsConnectionString));

        services.AddScoped<IAttachmentRepository, AttachmentRepository>();

        var pendingDirectory = configuration["AttachmentStorage:PendingPath"]
                               ?? Path.Combine(Path.GetTempPath(), "comments-spa", "attachments", "pending");

        services.AddSingleton<IAttachmentSourceStore>(new FileAttachmentSourceStore(pendingDirectory));

        services.AddScoped<IAttachmentImageProcessor, AttachmentImageProcessor>();

        var redisConnectionString = configuration.GetConnectionString("Redis")
                                    ?? throw new InvalidOperationException("Connection string 'Redis' is missing.");

        services.AddSingleton<IConnectionMultiplexer>(_ => ConnectionMultiplexer.Connect(redisConnectionString));

        services.AddSingleton<IAttachmentJobStatusStore, RedisAttachmentJobStatusStore>();

        var rabbitMq = configuration.GetRequiredSection("RabbitMq");

        services.AddScoped<IAttachmentJobQueue, RabbitMqAttachmentJobQueue>();

        services.AddMassTransit(bus =>
        {
            bus.AddConsumer<ProcessAttachmentConsumer>();
            bus.AddConsumer<ConfirmAttachmentDraftsConsumer>();

            bus.UsingRabbitMq((context, transport) =>
            {
                transport.Host(rabbitMq["Host"]!, rabbitMq["VirtualHost"]!, host =>
                {
                    host.Username(rabbitMq["Username"]!);
                    host.Password(rabbitMq["Password"]!);
                });

                transport.ReceiveEndpoint("process-attachments", endpoint =>
                {
                    endpoint.ConcurrentMessageLimit = 2;
                    endpoint.ConfigureConsumer<ProcessAttachmentConsumer>(context);
                });
                
                transport.ReceiveEndpoint("confirm-attachment-drafts", endpoint =>
                {
                    endpoint.ConfigureConsumer<ConfirmAttachmentDraftsConsumer>(context);
                });
            });
        });

        return services;
    }
}