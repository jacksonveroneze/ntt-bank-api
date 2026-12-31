using NttBankApi.Api.Endpoints.Extensions;

namespace NttBankApi.Api.Endpoints.Cards.v1;

internal static class RouteMappings
{
    private const string Resource = "cards";

    private const int Version = 1;

    extension(WebApplication app)
    {
        public WebApplication AddCardsEndpoints()
        {
            RouteGroupBuilder builder = RouteGroupBuilderFactory
                .Factory(app, Resource, Version);

            builder.AddGetCardTransactionsPaged();

            return app;
        }
    }
}
