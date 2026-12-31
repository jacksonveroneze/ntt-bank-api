using JacksonVeroneze.NET.Pagination.Offset;
using MapsterMapper;
using NttBankApi.Application.Abstractions.Repositories.Accounts;
using NttBankApi.Application.Features.Accounts.Common.Filters;
using NttBankApi.Domain.Accounts;
using NttBankApi.Domain.Errors;
using Result = JacksonVeroneze.NET.Result;

namespace NttBankApi.Application.Features.Accounts.GetAccountTransactionsPaged;

public sealed class GetAccountTransactionsPagedUseCase(
    IMapper mapper,
    IAccountRepository accountRepository,
    IAccountTransactionsRepository transactionsRepository) : IGetAccountTransactionsPagedUseCase
{
    public async Task<Result.Result<GetAccountTransactionsPagedResponse>> ExecuteAsync(
        GetAccountTransactionsPagedRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        var account = await accountRepository
            .GetByIdAsync(request.AccountId, cancellationToken);

        if (account is null)
        {
            return Result.Result<GetAccountTransactionsPagedResponse>
                .FromNotFound(DomainErrors.AccountError.NotFound);
        }

        var filter = mapper
            .Map<GetAccountTransactionsPagedRequest, AccountTransactionsPagedFilter>(request);

        var page = await transactionsRepository
            .GetPagedAsync(filter, cancellationToken);

        var response = mapper
            .Map<Page<AccountTransactions>, GetAccountTransactionsPagedResponse>(page);

        return Result.Result<GetAccountTransactionsPagedResponse>
            .WithSuccess(response);
    }
}
