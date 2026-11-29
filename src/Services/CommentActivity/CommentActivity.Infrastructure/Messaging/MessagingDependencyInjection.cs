using CommentActivity.Infrastructure.Messaging.Consumers;
using MassTransit;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CommentActivity.Infrastructure.Messaging;

public static class MessagingDependencyInjection
{
    public static IServiceCollection AddMessaging(this IServiceCollection services, IConfiguration configuration)
    {
        var rabbitMq = configuration.GetRequiredSection("RabbitMq");

        services.AddMassTransit(bus =>
        {
            bus.AddConsumer<CommentCreatedConsumer>();

            bus.UsingRabbitMq((context, transport) =>
            {
                transport.Host(rabbitMq["Host"]!, rabbitMq["VirtualHost"]!, host =>
                {
                    host.Username(rabbitMq["Username"]!);
                    host.Password(rabbitMq["Password"]!);
                });

                transport.ReceiveEndpoint("comment-activity",
                    endpoint => { endpoint.ConfigureConsumer<CommentCreatedConsumer>(context); });
            });
        });

        return services;
    }
}