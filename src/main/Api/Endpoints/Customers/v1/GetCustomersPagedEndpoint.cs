using FluentValidation;
using FluentValidation.Results;
using MapsterMapper;
using Microsoft.AspNetCore.Mvc;
using NttBankApi.Api.Endpoints.Customers.v1.Models;
using NttBankApi.Api.Endpoints.Extensions;
using NttBankApi.Application.Features.Customers.GetCustomersPaged;
using NttBankApi.Infrastructure.Security;

namespace NttBankApi.Api.Endpoints.Customers.v1;

internal static class GetCustomersPagedEndpoint
{
    extension(RouteGroupBuilder builder)
    {
        public RouteGroupBuilder AddGetPaged()
        {
            builder.MapGet(string.Empty, async (
                    [FromServices] IMapper mapper,
                    [FromServices] IValidator<GetCustomersPagedRequest> validator,
                    [FromServices] IGetCustomersPagedUseCase useCase,
                    [AsParameters] GetCustomersPagedRestRequest request,
                    CancellationToken cancellationToken) =>
                {
                    var input = mapper.Map<GetCustomersPagedRestRequest,
                        GetCustomersPagedRequest>(request);

                    ValidationResult validation = await validator
                        .ValidateAsync(input, cancellationToken);

                    if (!validation.IsValid)
                    {
                        return Results.ValidationProblem(
                            validation.ToDictionary());
                    }

                    var output = await useCase.ExecuteAsync(
                        input, cancellationToken);

                    if (output.IsFailure)
                    {
                        return output.ToIResult();
                    }

                    var response = mapper.Map<GetCustomersPagedResponse,
                        GetCustomersPagedRestResponse>(output.Value!);

                    return Results.Ok(response);
                })
                .Produces<GetCustomersPagedRestResponse>()
                .AddDefaultResponseEndpoints()
                .RequireAuthorization(AuthorizationPolicies.CustomersRead);

            return builder;
        }
    }
}
