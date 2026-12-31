using JacksonVeroneze.NET.Pagination.Offset;
using MapsterMapper;
using NttBankApi.Application.Abstractions.Repositories.Accounts;
using NttBankApi.Application.Abstractions.Repositories.Transactions;
using NttBankApi.Application.Features.Transactions.Common.Filters;
using NttBankApi.Domain.Errors;
using NttBankApi.Domain.Transactions;
using Result = JacksonVeroneze.NET.Result;

namespace NttBankApi.Application.Features.Transactions.GetTransactionsPaged;

public sealed class GetTransactionsPagedUseCase(
    IMapper mapper,
    IAccountRepository accountRepository,
    IAccountTransactionsRepository transactionsRepository) : IGetTransactionsPagedUseCase
{
    public async Task<Result.Result<GetTransactionsPagedResponse>> ExecuteAsync(
        GetTransactionsPagedRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        var account = await accountRepository
            .GetByIdAsync(request.AccountId, cancellationToken);

        if (account is null)
        {
            return Result.Result<GetTransactionsPagedResponse>
                .FromNotFound(DomainErrors.AccountError.NotFound);
        }

        var filter = mapper
            .Map<GetTransactionsPagedRequest, AccountTransactionsPagedFilter>(request);

        var page = await transactionsRepository
            .GetPagedAsync(filter, cancellationToken);

        var response = mapper
            .Map<Page<AccountTransactions>, GetTransactionsPagedResponse>(page);

        return Result.Result<GetTransactionsPagedResponse>
            .WithSuccess(response);
    }
}
