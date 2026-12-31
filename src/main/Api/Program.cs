using CorrelationId;
using NttBankApi.Api.Endpoints.Accounts.v1;
using NttBankApi.Api.Endpoints.Accounts.v1.Models;
using NttBankApi.Api.Endpoints.Branches.v1;
using NttBankApi.Api.Endpoints.Cards.v1;
using NttBankApi.Api.Endpoints.Cards.v1.Models;
using NttBankApi.Api.Endpoints.Customers.v1;
using NttBankApi.Api.Endpoints.Customers.v1.Models;
using NttBankApi.Infrastructure.Configurations;
using NttBankApi.Infrastructure.Extensions;

var builder = WebApplication
    .CreateSlimBuilder(args);

builder.Services.AddAppConfigs(builder.Configuration);

var appConfiguration = builder.Configuration
    .Get<AppConfiguration>()!;

builder.AddLogger(appConfiguration);

builder.Services
    .AddAppAuthentication(appConfiguration)
    .AddAppAuthorization(appConfiguration)
    .AddCached(appConfiguration)
    .AddJsonOptionsSerialize()
    .AddCorrelation()
    .AddCultureConfiguration()
    .AddMapper(
        new GetCustomersPagedRestMapper(),
        new GetAccountsPagedRestMapper(),
        new GetCardsPagedRestMapper(),
        new GetAccountTransactionsPagedRestMapper(),
        new GetCardTransactionsPagedRestMapper())
    .AddDatabase(appConfiguration, builder.Environment)
    .AddApplicationServices()
    .AddOpenTelemetry(appConfiguration)
    .AddHealthCheck(appConfiguration);

var app = builder.Build();

app.UseCorrelationId();
app.UseRouting();
app.AddHealthCheckEndpoints();
app.UseOpenTelemetryPrometheusScrapingEndpoint("metrics");
app.UseAuthentication();
app.UseAuthorization();
app.AddCustomersEndpoints();
app.AddAccountsEndpoints();
app.AddCardsEndpoints();
app.AddBranchesEndpoints();

await app.RunAsync();

public partial class Program;
