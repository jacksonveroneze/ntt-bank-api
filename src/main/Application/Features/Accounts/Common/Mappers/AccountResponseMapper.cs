using Mapster;
using NttBankApi.Application.Features.Accounts.Common.Models;
using NttBankApi.Domain.Accounts;

namespace NttBankApi.Application.Features.Accounts.Common.Mappers;

public sealed class AccountResponseMapper : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        ArgumentNullException.ThrowIfNull(config);

        config.NewConfig<Account, AccountResponse>()
            .Map(dest => dest.Id, src => src.Id)
            .Map(dest => dest.CustomerId, src => src.CustomerId)
            .Map(dest => dest.BranchId, src => src.BranchId)
            .Map(dest => dest.AccountType, src => src.AccountType)
            .Map(dest => dest.Balance, src => src.Balance)
            .Map(dest => dest.OpenDate, src => src.OpenDate)
            .Map(dest => dest.Status, src => src.Status);
    }
}
