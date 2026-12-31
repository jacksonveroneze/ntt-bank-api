using NttBankApi.Application.Common.Models.Response;
using NttBankApi.Application.Features.Branches.Common.Models;

namespace NttBankApi.Application.Features.Branches.GetBranchById;

public sealed record GetBranchByIdResponse
    : DataResponse<BranchResponse>;
