using NttBankApi.Application.Abstractions.UseCases;

namespace NttBankApi.Application.Features.Branches.GetBranchById;

public sealed record GetBranchByIdRequest(
    int Id) : IBaseRequest;
