using Microsoft.AspNetCore.Mvc;
using NttBankApi.Api.Endpoints.Extensions;
using NttBankApi.Application.Features.Accounts.GetAccountById;
using NttBankApi.Infrastructure.Security;

namespace NttBankApi.Api.Endpoints.Accounts.v1;

internal static class GetAccountByIdEndpoint
{
    extension(RouteGroupBuilder builder)
    {
        public RouteGroupBuilder AddGetById()
        {
            builder.MapGet("{id:int}", async (
                    [FromServices] IGetAccountByIdUseCase useCase,
                    int id,
                    CancellationToken cancellationToken) =>
                {
                    GetAccountByIdRequest input = new(id);

                    var output = await useCase.ExecuteAsync(
                        input, cancellationToken);

                    return output.ToIResult();
                })
                .WithName(RouteNames.GetAccountById)
                .Produces<GetAccountByIdResponse>()
                .AddDefaultResponseEndpoints()
                .RequireAuthorization(AuthorizationPolicies.AccountsRead);

            return builder;
        }
    }
}
