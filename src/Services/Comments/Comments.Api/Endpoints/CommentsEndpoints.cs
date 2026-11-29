namespace Comments.Api.Endpoints;

public static class CommentsEndpoints
{
    public static void MapCommentsEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var comments = endpoints.MapGroup("/api/comments");

        comments.MapGet("/health", GetHealth);
    }

    private static IResult GetHealth()
    {
        return TypedResults.Ok(new
        {
            service = "Comments.Api",
            status = "ok"
        });
    }
}