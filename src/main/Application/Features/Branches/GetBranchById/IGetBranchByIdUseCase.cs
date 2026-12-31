using NttBankApi.Application.Abstractions.UseCases;
using Result = JacksonVeroneze.NET.Result;

namespace NttBankApi.Application.Features.Branches.GetBranchById;

public interface IGetBranchByIdUseCase :
    IUseCase<GetBranchByIdRequest, Result.Result<GetBranchByIdResponse>>;
