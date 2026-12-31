using FluentValidation;
using FluentValidation.Results;
using MapsterMapper;
using Microsoft.AspNetCore.Mvc;
using NttBankApi.Api.Endpoints.Customers.v1.Models;
using NttBankApi.Api.Endpoints.Extensions;
using NttBankApi.Application.Features.Cards.GetCardsPaged;
using NttBankApi.Infrastructure.Security;

namespace NttBankApi.Api.Endpoints.Customers.v1;

internal static class GetCardsPagedEndpoint
{
    extension(RouteGroupBuilder builder)
    {
        public RouteGroupBuilder AddGetCardsPaged()
        {
            builder.MapGet("{customerId:int}/cards", async (
                    [FromServices] IMapper mapper,
                    [FromServices] IValidator<GetCardsPagedRequest> validator,
                    [FromServices] IGetCardsPagedUseCase useCase,
                    [AsParameters] GetCardsPagedRestRequest request,
                    CancellationToken cancellationToken) =>
                {
                    var input = mapper.Map<GetCardsPagedRestRequest,
                        GetCardsPagedRequest>(request);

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

                    var response = mapper.Map<GetCardsPagedResponse,
                        GetCardsPagedRestResponse>(value);

                    return Results.Ok(response);
                })
                .Produces<GetCardsPagedRestResponse>()
                .AddDefaultResponseEndpoints()
                .RequireAuthorization(AuthorizationPolicies.CardsRead);

            return builder;
        }
    }
}
