using FluentValidation;
using FluentValidation.Results;
using MapsterMapper;
using Microsoft.AspNetCore.Mvc;
using NttBankApi.Api.Endpoints.Customers.v1.Models;
using NttBankApi.Api.Endpoints.Extensions;
using NttBankApi.Application.Features.Accounts.GetAccountsPaged;
using NttBankApi.Infrastructure.Security;

namespace NttBankApi.Api.Endpoints.Customers.v1;

internal static class GetAccountsPagedEndpoint
{
    extension(RouteGroupBuilder builder)
    {
        public RouteGroupBuilder AddGetAccountsPaged()
        {
            builder.MapGet("{customerId:int}/accounts", async (
                    [FromServices] IMapper mapper,
                    [FromServices] IValidator<GetAccountsPagedRequest> validator,
                    [FromServices] IGetAccountsPagedUseCase useCase,
                    [AsParameters] GetAccountsPagedRestRequest request,
                    CancellationToken cancellationToken) =>
                {
                    var input = mapper.Map<GetAccountsPagedRestRequest,
                        GetAccountsPagedRequest>(request);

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

                    var response = mapper.Map<GetAccountsPagedResponse,
                        GetAccountsPagedRestResponse>(value);

                    return Results.Ok(response);
                })
                .Produces<GetAccountsPagedRestResponse>()
                .AddDefaultResponseEndpoints()
                .RequireAuthorization(AuthorizationPolicies.AccountsRead);

            return builder;
        }
    }
}
