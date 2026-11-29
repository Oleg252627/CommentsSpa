using Comments.Api.Endpoints;
using Comments.Api.GraphQL;
using Comments.Application;
using Comments.Infrastructure;
using Comments.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

builder.Services
    .AddGraphQLServer()
    .AddQueryType<CommentQueries>()
    .AddMutationType<CommentMutations>();

var app = builder.Build();

await app.Services.ApplyCommentsMigrationsAsync();

app.MapCommentsEndpoints();
app.MapGraphQlEndpoints();
app.MapCaptchaEndpoints();

app.Run();