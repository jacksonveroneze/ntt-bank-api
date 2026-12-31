using FluentValidation;
using FluentValidation.Results;
using MapsterMapper;
using Microsoft.AspNetCore.Mvc;
using NttBankApi.Api.Endpoints.Accounts.v1.Models;
using NttBankApi.Api.Endpoints.Extensions;
using NttBankApi.Application.Features.Accounts.GetAccountTransactionsPaged;
using NttBankApi.Infrastructure.Security;

namespace NttBankApi.Api.Endpoints.Accounts.v1;

internal static class GetAccountTransactionsPagedEndpoint
{
    extension(RouteGroupBuilder builder)
    {
        public RouteGroupBuilder AddGetAccountTransactionsPaged()
        {
            builder.MapGet("{accountId:int}/transactions", async (
                    [FromServices] IMapper mapper,
                    [FromServices] IValidator<GetAccountTransactionsPagedRequest> validator,
                    [FromServices] IGetAccountTransactionsPagedUseCase useCase,
                    [AsParameters] GetAccountTransactionsPagedRestRequest request,
                    CancellationToken cancellationToken) =>
                {
                    var input = mapper.Map<GetAccountTransactionsPagedRestRequest,
                        GetAccountTransactionsPagedRequest>(request);

                    ValidationResult validation = await validator
                        .ValidateAsync(input, cancellationToken);

                    if (!validation.IsValid)
                    {
                        return Results.ValidationProblem(
                            validation.ToDictionary());
                    }

                    var output = await useCase.ExecuteAsync(
                        input, cancellationToken);

                    return output.ToIResult();
                })
                .Produces<GetAccountTransactionsPagedResponse>()
                .AddDefaultResponseEndpoints()
                .RequireAuthorization(AuthorizationPolicies.AccountsTransactionsRead);

            return builder;
        }
    }
}
