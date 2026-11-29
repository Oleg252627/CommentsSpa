namespace Comments.Api.Endpoints;

public static class GraphQlEndpoints
{
    public static void MapGraphQlEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGraphQL("/graphql");
    }
}