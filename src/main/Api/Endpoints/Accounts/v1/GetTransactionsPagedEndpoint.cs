using FluentValidation;
using FluentValidation.Results;
using MapsterMapper;
using Microsoft.AspNetCore.Mvc;
using NttBankApi.Api.Endpoints.Accounts.v1.Models;
using NttBankApi.Api.Endpoints.Extensions;
using NttBankApi.Application.Features.Transactions.GetTransactionsPaged;
using NttBankApi.Infrastructure.Security;

namespace NttBankApi.Api.Endpoints.Accounts.v1;

internal static class GetTransactionsPagedEndpoint
{
    extension(RouteGroupBuilder builder)
    {
        public RouteGroupBuilder AddGetTransactionsPaged()
        {
            builder.MapGet("{accountId:int}/transactions", async (
                    [FromServices] IMapper mapper,
                    [FromServices] IValidator<GetTransactionsPagedRequest> validator,
                    [FromServices] IGetTransactionsPagedUseCase useCase,
                    [AsParameters] GetTransactionsPagedRestRequest request,
                    CancellationToken cancellationToken) =>
                {
                    var input = mapper.Map<GetTransactionsPagedRestRequest,
                        GetTransactionsPagedRequest>(request);

                    ValidationResult validation = await validator
                        .ValidateAsync(input, cancellationToken);

                    if (!validation.IsValid)
                    {
                        return Results.ValidationProblem(validation.ToDictionary());
                    }

                    var output = await useCase.ExecuteAsync(
                        input, cancellationToken);

                    if (output.IsFailure)
                    {
                        return output.ToIResult();
                    }

                    var value = output.Value
                        ?? throw new InvalidOperationException("Missing result value.");

                    var response = mapper.Map<GetTransactionsPagedResponse,
                        GetTransactionsPagedRestResponse>(value);

                    return Results.Ok(response);
                })
                .Produces<GetTransactionsPagedRestResponse>()
                .AddDefaultResponseEndpoints()
                .RequireAuthorization(AuthorizationPolicies.TransactionsRead);

            return builder;
        }
    }
}
