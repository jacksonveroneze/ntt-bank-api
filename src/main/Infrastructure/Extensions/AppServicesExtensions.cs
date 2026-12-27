using System.Diagnostics.CodeAnalysis;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using NttBankApi.Application.Abstractions.Repositories.Accounts;
using NttBankApi.Application.Abstractions.Repositories.Cards;
using NttBankApi.Application.Abstractions.Repositories.Customers;
using NttBankApi.Application.Features.Accounts.GetAccountById;
using NttBankApi.Application.Features.Accounts.GetAccountsPaged;
using NttBankApi.Application.Features.Cards.GetCardsPaged;
using NttBankApi.Application.Features.Customers.DeleteCustomerById;
using NttBankApi.Application.Features.Customers.GetCustomerById;
using NttBankApi.Application.Features.Customers.GetCustomersPaged;
using NttBankApi.Infrastructure.Repositories.Accounts;
using NttBankApi.Infrastructure.Repositories.Cards;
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
        services.AddScoped<IDeleteCustomerByIdUseCase, DeleteCustomerByIdUseCase>();

        services.AddScoped<IGetCustomersPagedUseCase, GetCustomersPagedUseCase>();
        services.AddScoped<IValidator<GetCustomersPagedRequest>, GetCustomersPagedValidator>();

        services.AddScoped<IAccountRepository, AccountRepository>();
        services.AddScoped<IGetAccountByIdUseCase, GetAccountByIdUseCase>();
        services.AddScoped<IGetAccountsPagedUseCase, GetAccountsPagedUseCase>();
        services.AddScoped<IValidator<GetAccountsPagedRequest>, GetAccountsPagedValidator>();

        services.AddScoped<ICardRepository, CardRepository>();
        services.AddScoped<IGetCardsPagedUseCase, GetCardsPagedUseCase>();
        services.AddScoped<IValidator<GetCardsPagedRequest>, GetCardsPagedValidator>();

        #endregion

        return services;
    }
}
