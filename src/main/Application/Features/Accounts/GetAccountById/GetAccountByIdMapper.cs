using Mapster;
using NttBankApi.Domain.Accounts;

namespace NttBankApi.Application.Features.Accounts.GetAccountById;

public sealed class GetAccountByIdMapper : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        ArgumentNullException.ThrowIfNull(config);

        config.NewConfig<Account, GetAccountByIdResponse>()
            .Map(dest => dest.Data, src => src);
    }
}
