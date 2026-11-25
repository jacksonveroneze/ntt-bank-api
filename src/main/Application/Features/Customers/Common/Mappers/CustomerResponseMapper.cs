using Mapster;
using NttBankApi.Application.Features.Customers.Common.Models;
using NttBankApi.Domain.Customers;

namespace NttBankApi.Application.Features.Customers.Common.Mappers;

public sealed class CustomerResponseMapper : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        ArgumentNullException.ThrowIfNull(config);

        config.NewConfig<Customer, CustomerResponse>()
            .Map(dest => dest.Id, src => src.Id)
            .Map(dest => dest.Name, src => src.Name)
            .Map(dest => dest.Email, src => src.Email.Value)
            .Map(dest => dest.City, src => src.City)
            .Map(dest => dest.State, src => src.State)
            .Map(dest => dest.JoinDate, src => src.JoinDate)
            .Map(dest => dest.CreatedAt, src => src.CreatedAt)
            .Map(dest => dest.Gender, src => src.Gender)
            .Map(dest => dest.Status, src => src.Status);
    }
}
