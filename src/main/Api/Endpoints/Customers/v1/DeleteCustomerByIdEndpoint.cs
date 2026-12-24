using Microsoft.AspNetCore.Mvc;
using NttBankApi.Api.Endpoints.Extensions;
using NttBankApi.Application.Features.Customers.DeleteCustomerById;
using NttBankApi.Infrastructure.Security;

namespace NttBankApi.Api.Endpoints.Customers.v1;

internal static class DeleteCustomerByIdEndpoint
{
    extension(RouteGroupBuilder builder)
    {
        public RouteGroupBuilder AddDeleteById()
        {
            builder.MapDelete("{id:int}", async (
                    [FromServices] IDeleteCustomerByIdUseCase useCase,
                    int id,
                    CancellationToken cancellationToken) =>
                {
                    DeleteCustomerByIdRequest input = new(id);

                    var output = await useCase.ExecuteAsync(
                        input, cancellationToken);

                    return output.ToIResult();
                })
                .WithName(RouteNames.DeleteCustomerById)
                .Produces(StatusCodes.Status204NoContent)
                .ProducesProblem(StatusCodes.Status401Unauthorized)
                .ProducesProblem(StatusCodes.Status403Forbidden)
                .ProducesProblem(StatusCodes.Status404NotFound)
                .ProducesProblem(StatusCodes.Status500InternalServerError)
                .RequireAuthorization(AuthorizationPolicies.CustomersDelete);

            return builder;
        }
    }
}
