using Mapster;
using NttBankApi.Domain.Branches;

namespace NttBankApi.Application.Features.Branches.GetBranchById;

public sealed class GetBranchByIdMapper : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        ArgumentNullException.ThrowIfNull(config);

        config.NewConfig<Branch, GetBranchByIdResponse>()
            .Map(dest => dest.Data, src => src);
    }
}
