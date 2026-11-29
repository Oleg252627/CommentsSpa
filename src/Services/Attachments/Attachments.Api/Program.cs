using Attachments.Api.Endpoints;
using Attachments.Application;
using Attachments.Infrastructure;
using Attachments.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

await using (var scope = app.Services.CreateAsyncScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AttachmentsDbContext>();
    await dbContext.Database.MigrateAsync();
}

app.MapAttachmentEndpoints();

app.Run();