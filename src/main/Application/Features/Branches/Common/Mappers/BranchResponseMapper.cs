using Mapster;
using NttBankApi.Application.Features.Branches.Common.Models;
using NttBankApi.Domain.Branches;

namespace NttBankApi.Application.Features.Branches.Common.Mappers;

public sealed class BranchResponseMapper : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        ArgumentNullException.ThrowIfNull(config);

        config.NewConfig<Branch, BranchResponse>()
            .Map(dest => dest.Id, src => src.Id)
            .Map(dest => dest.BranchName, src => src.BranchName)
            .Map(dest => dest.City, src => src.City)
            .Map(dest => dest.State, src => src.State)
            .Map(dest => dest.OpenedDate, src => src.OpenedDate)
            .Map(dest => dest.IfscCode, src => src.IfscCode);
    }
}
