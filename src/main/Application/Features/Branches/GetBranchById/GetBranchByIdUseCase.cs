using MapsterMapper;
using NttBankApi.Application.Abstractions.Repositories.Branches;
using NttBankApi.Domain.Branches;
using NttBankApi.Domain.Errors;
using Result = JacksonVeroneze.NET.Result;

namespace NttBankApi.Application.Features.Branches.GetBranchById;

public sealed class GetBranchByIdUseCase(
    IMapper mapper,
    IBranchRepository repository) : IGetBranchByIdUseCase
{
    public async Task<Result.Result<GetBranchByIdResponse>> ExecuteAsync(
        GetBranchByIdRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        var entity = await repository
            .GetByIdAsync(request.Id, cancellationToken);

        if (entity is null)
        {
            return Result.Result<GetBranchByIdResponse>
                .FromNotFound(DomainErrors.BranchError.NotFound);
        }

        var response = mapper
            .Map<Branch, GetBranchByIdResponse>(entity);

        return Result.Result<GetBranchByIdResponse>
            .WithSuccess(response);
    }
}
