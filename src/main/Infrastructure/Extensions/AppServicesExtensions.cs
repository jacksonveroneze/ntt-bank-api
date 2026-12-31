using System.Diagnostics.CodeAnalysis;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using NttBankApi.Application.Abstractions.Repositories.Accounts;
using NttBankApi.Application.Abstractions.Repositories.Branches;
using NttBankApi.Application.Abstractions.Repositories.Cards;
using NttBankApi.Application.Abstractions.Repositories.Customers;
using NttBankApi.Application.Features.Accounts.GetAccountById;
using NttBankApi.Application.Features.Accounts.GetAccountsPaged;
using NttBankApi.Application.Features.Accounts.GetAccountTransactionsPaged;
using NttBankApi.Application.Features.Branches.GetBranchById;
using NttBankApi.Application.Features.Cards.GetCardsPaged;
using NttBankApi.Application.Features.Cards.GetCardTransactionsPaged;
using NttBankApi.Application.Features.Customers.GetCustomerById;
using NttBankApi.Application.Features.Customers.GetCustomersPaged;
using NttBankApi.Infrastructure.Repositories.Accounts;
using NttBankApi.Infrastructure.Repositories.Branches;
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

        services.AddScoped<IGetCustomersPagedUseCase, GetCustomersPagedUseCase>();
        services.AddScoped<IValidator<GetCustomersPagedRequest>, GetCustomersPagedValidator>();

        services.AddScoped<IAccountRepository, AccountRepository>();
        services.AddScoped<IGetAccountByIdUseCase, GetAccountByIdUseCase>();
        services.AddScoped<IGetAccountsPagedUseCase, GetAccountsPagedUseCase>();
        services.AddScoped<IValidator<GetAccountsPagedRequest>, GetAccountsPagedValidator>();

        services.AddScoped<IBranchRepository, BranchRepository>();
        services.AddScoped<IGetBranchByIdUseCase, GetBranchByIdUseCase>();

        services.AddScoped<ICardRepository, CardRepository>();
        services.AddScoped<IGetCardsPagedUseCase, GetCardsPagedUseCase>();
        services.AddScoped<IValidator<GetCardsPagedRequest>, GetCardsPagedValidator>();

        services.AddScoped<IAccountTransactionsRepository, AccountTransactionsRepository>();
        services.AddScoped<IGetAccountTransactionsPagedUseCase, GetAccountTransactionsPagedUseCase>();
        services.AddScoped<IValidator<GetAccountTransactionsPagedRequest>, GetAccountTransactionsPagedValidator>();

        services.AddScoped<ICardTransactionsRepository, CardTransactionsRepository>();
        services.AddScoped<IGetCardTransactionsPagedUseCase, GetCardTransactionsPagedUseCase>();
        services.AddScoped<IValidator<GetCardTransactionsPagedRequest>,
            GetCardTransactionsPagedValidator>();

        #endregion

        return services;
    }
}
