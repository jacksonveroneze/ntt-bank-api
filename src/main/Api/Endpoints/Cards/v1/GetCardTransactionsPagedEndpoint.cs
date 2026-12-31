using FluentValidation;
using FluentValidation.Results;
using MapsterMapper;
using Microsoft.AspNetCore.Mvc;
using NttBankApi.Api.Endpoints.Cards.v1.Models;
using NttBankApi.Api.Endpoints.Extensions;
using NttBankApi.Application.Features.Transactions.GetCardTransactionsPaged;
using NttBankApi.Infrastructure.Security;

namespace NttBankApi.Api.Endpoints.Cards.v1;

internal static class GetCardTransactionsPagedEndpoint
{
    extension(RouteGroupBuilder builder)
    {
        public RouteGroupBuilder AddGetCardTransactionsPaged()
        {
            builder.MapGet("{cardId:int}/transactions", async (
                    [FromServices] IMapper mapper,
                    [FromServices] IValidator<GetCardTransactionsPagedRequest> validator,
                    [FromServices] IGetCardTransactionsPagedUseCase useCase,
                    [AsParameters] GetCardTransactionsPagedRestRequest request,
                    CancellationToken cancellationToken) =>
                {
                    var input = mapper.Map<GetCardTransactionsPagedRestRequest,
                        GetCardTransactionsPagedRequest>(request);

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

                    var response = mapper.Map<GetCardTransactionsPagedResponse,
                        GetCardTransactionsPagedRestResponse>(value);

                    return Results.Ok(response);
                })
                .Produces<GetCardTransactionsPagedRestResponse>()
                .AddDefaultResponseEndpoints()
                .RequireAuthorization(AuthorizationPolicies.CardTransactionsRead);

            return builder;
        }
    }
}
