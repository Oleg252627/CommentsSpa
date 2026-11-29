using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Comments.Infrastructure.Persistence;

public static class DatabaseMigrationExtensions
{
    public static async Task ApplyCommentsMigrationsAsync(this IServiceProvider services)
    {
        await using var scope = services.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<CommentsDbContext>();

        await dbContext.Database.MigrateAsync();
    }
}