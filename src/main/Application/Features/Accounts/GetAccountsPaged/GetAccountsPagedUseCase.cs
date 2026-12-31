using JacksonVeroneze.NET.Pagination.Offset;
using MapsterMapper;
using NttBankApi.Application.Abstractions.Repositories.Accounts;
using NttBankApi.Application.Abstractions.Repositories.Customers;
using NttBankApi.Application.Features.Accounts.Common.Filters;
using NttBankApi.Domain.Accounts;
using NttBankApi.Domain.Errors;
using Result = JacksonVeroneze.NET.Result;

namespace NttBankApi.Application.Features.Accounts.GetAccountsPaged;

public sealed class GetAccountsPagedUseCase(
    IMapper mapper,
    ICustomerRepository customerRepository,
    IAccountRepository accountRepository) : IGetAccountsPagedUseCase
{
    public async Task<Result.Result<GetAccountsPagedResponse>> ExecuteAsync(
        GetAccountsPagedRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        var customer = await customerRepository
            .GetByIdAsync(request.CustomerId, cancellationToken);

        if (customer is null)
        {
            return Result.Result<GetAccountsPagedResponse>
                .FromNotFound(DomainErrors.CustomerError.NotFound);
        }

        var filter = mapper
            .Map<GetAccountsPagedRequest, AccountPagedFilter>(request);

        var page = await accountRepository
            .GetPagedAsync(filter, cancellationToken);

        var response = mapper
            .Map<Page<Account>, GetAccountsPagedResponse>(page);

        return Result.Result<GetAccountsPagedResponse>
            .WithSuccess(response);
    }
}
