using CommentActivity.Api.Hubs;
using CommentActivity.Api.Notifications;
using CommentActivity.Application.Interfaces;
using CommentActivity.Application.Services;
using CommentActivity.Infrastructure.Messaging;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSignalR();
builder.Services.AddScoped<CommentCreatedHandler>();
builder.Services.AddScoped<ICommentNotifier, SignalRCommentNotifier>();

builder.Services.AddMessaging(builder.Configuration);

var app = builder.Build();

app.MapHub<CommentsHub>("/hubs/comments");

app.Run();