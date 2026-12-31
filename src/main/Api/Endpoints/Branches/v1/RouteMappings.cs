using NttBankApi.Api.Endpoints.Extensions;

namespace NttBankApi.Api.Endpoints.Branches.v1;

internal static class RouteMappings
{
    private const string Resource = "branches";

    private const int Version = 1;

    extension(WebApplication app)
    {
        public WebApplication AddBranchesEndpoints()
        {
            RouteGroupBuilder builder = RouteGroupBuilderFactory
                .Factory(app, Resource, Version);

            builder.AddGetById();

            return app;
        }
    }
}
