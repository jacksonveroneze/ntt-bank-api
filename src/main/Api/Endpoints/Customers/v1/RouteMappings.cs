using NttBankApi.Api.Endpoints.Extensions;

namespace NttBankApi.Api.Endpoints.Customers.v1;

internal static class RouteMappings
{
    private const string Resource = "customers";

    private const int Version = 1;

    extension(WebApplication app)
    {
        public WebApplication AddCustomersEndpoints()
        {
            RouteGroupBuilder builder = RouteGroupBuilderFactory
                .Factory(app, Resource, Version);

            builder.AddGetById();
            builder.AddGetPaged();
            builder.AddDeleteById();
            builder.AddGetCardsPaged();
            builder.AddGetAccountsPaged();

            return app;
        }
    }
}
