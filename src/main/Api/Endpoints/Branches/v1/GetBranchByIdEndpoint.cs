using Microsoft.AspNetCore.Mvc;
using NttBankApi.Api.Endpoints.Extensions;
using NttBankApi.Application.Features.Branches.GetBranchById;
using NttBankApi.Infrastructure.Security;

namespace NttBankApi.Api.Endpoints.Branches.v1;

internal static class GetBranchByIdEndpoint
{
    extension(RouteGroupBuilder builder)
    {
        public RouteGroupBuilder AddGetById()
        {
            builder.MapGet("{branchId:int}", async (
                    [FromServices] IGetBranchByIdUseCase useCase,
                    int branchId,
                    CancellationToken cancellationToken) =>
                {
                    GetBranchByIdRequest input = new(branchId);

                    var output = await useCase.ExecuteAsync(
                        input, cancellationToken);

                    return output.ToIResult();
                })
                .WithName(RouteNames.GetBranchById)
                .Produces<GetBranchByIdResponse>()
                .AddDefaultResponseEndpoints()
                .RequireAuthorization(AuthorizationPolicies.BranchesRead);

            return builder;
        }
    }
}
