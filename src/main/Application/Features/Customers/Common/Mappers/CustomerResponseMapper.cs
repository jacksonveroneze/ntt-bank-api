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
            .Map(dest => dest.Gender, src => src.Gender)
            .Map(dest => dest.DateOfBirth, src => src.DateOfBirth)
            .Map(dest => dest.City, src => src.City)
            .Map(dest => dest.State, src => src.State)
            .Map(dest => dest.Phone, src => src.Phone)
            .Map(dest => dest.Email,
                src => src.Email == null ? null : src.Email.Value)
            .Map(dest => dest.Occupation, src => src.Occupation)
            .Map(dest => dest.AnnualIncome, src => src.AnnualIncome)
            .Map(dest => dest.JoinDate, src => src.JoinDate)
            .Map(dest => dest.CreditScore, src => src.CreditScore);
    }
}
