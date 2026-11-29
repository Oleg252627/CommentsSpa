using Comments.Application.Captcha.Interfaces;
using Comments.Application.Comments.Interfaces;
using Comments.Infrastructure.Attachments;
using Comments.Infrastructure.Caching;
using Comments.Infrastructure.Captcha;
using Comments.Infrastructure.Persistence;
using Comments.Infrastructure.Persistence.Repositories;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StackExchange.Redis;

namespace Comments.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Comments")
                               ?? throw new InvalidOperationException("Connection string 'Comments' is missing.");

        services.AddDbContext<CommentsDbContext>(options => options.UseNpgsql(connectionString));

        services.AddScoped<ICommentRepository, CommentRepository>();

        var rabbitMq = configuration.GetRequiredSection("RabbitMq");

        services.AddMassTransit(bus =>
        {
            bus.AddEntityFrameworkOutbox<CommentsDbContext>(outbox =>
            {
                outbox.UsePostgres();
                outbox.UseBusOutbox();
            });

            bus.UsingRabbitMq((_, transport) =>
            {
                transport.Host(rabbitMq["Host"]!, rabbitMq["VirtualHost"]!, host =>
                {
                    host.Username(rabbitMq["Username"]!);
                    host.Password(rabbitMq["Password"]!);
                });
            });
        });

        var redisConnectionString = configuration.GetConnectionString("Redis") 
                                    ?? throw new InvalidOperationException("Connection string 'Redis' is missing.");

        services.AddSingleton<IConnectionMultiplexer>(_ => ConnectionMultiplexer.Connect(redisConnectionString));

        services.AddSingleton<IRootCommentsCache, RedisRootCommentsCache>();
        services.AddSingleton<ICaptchaStore, RedisCaptchaStore>();
        services.AddSingleton<ICaptchaImageRenderer, SkiaCaptchaImageRenderer>();
        
        var attachmentsApiUrl = configuration["AttachmentsApi:BaseUrl"]
                                ?? throw new InvalidOperationException("AttachmentsApi:BaseUrl is missing.");

        services.AddHttpClient<IAttachmentDraftClient, AttachmentDraftClient>(client =>
            client.BaseAddress = new Uri(attachmentsApiUrl));

        return services;
    }
}