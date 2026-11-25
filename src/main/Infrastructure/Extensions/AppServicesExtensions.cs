using System.Diagnostics.CodeAnalysis;
using Microsoft.Extensions.DependencyInjection;
using NttBankApi.Application.Abstractions.Repositories.Customers;
using NttBankApi.Application.Features.Customers.GetCustomerById;
using NttBankApi.Infrastructure.Repositories.Customers;

namespace NttBankApi.Infrastructure.Extensions;

[ExcludeFromCodeCoverage]
public static class AppServicesExtensions
{
    public static IServiceCollection AddApplicationServices(
        this IServiceCollection services)
    {
        #region Feature

        services.AddScoped<ICustomerRepository, CustomerRepository>();
        services.AddScoped<IGetCustomerByIdUseCase, GetCustomerByIdUseCase>();

        #endregion

        return services;
    }
}
