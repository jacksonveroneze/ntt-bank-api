using NttBankApi.Api.Endpoints.Extensions;

namespace NttBankApi.Api.Endpoints.Accounts.v1;

internal static class RouteMappings
{
    private const string Resource = "accounts";

    private const int Version = 1;

    extension(WebApplication app)
    {
        public WebApplication AddAccountsEndpoints()
        {
            RouteGroupBuilder builder = RouteGroupBuilderFactory
                .Factory(app, Resource, Version);

            builder.AddGetById();
            builder.AddGetAccountTransactionsPaged();

            return app;
        }
    }
}
