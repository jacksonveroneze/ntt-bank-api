using JacksonVeroneze.NET.Pagination.Offset;
using MapsterMapper;
using NttBankApi.Application.Abstractions.Repositories.Accounts;
using NttBankApi.Application.Features.Accounts.Common.Filters;
using NttBankApi.Domain.Accounts;
using Result = JacksonVeroneze.NET.Result;

namespace NttBankApi.Application.Features.Accounts.GetAccountsPaged;

public sealed class GetAccountsPagedUseCase(
    IMapper mapper,
    IAccountRepository repository) : IGetAccountsPagedUseCase
{
    public async Task<Result.Result<GetAccountsPagedResponse>> ExecuteAsync(
        GetAccountsPagedRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        var filter = mapper
            .Map<GetAccountsPagedRequest, AccountPagedFilter>(request);

        var page = await repository
            .GetPagedAsync(filter, cancellationToken);

        var response = mapper
            .Map<Page<Account>, GetAccountsPagedResponse>(page);

        return Result.Result<GetAccountsPagedResponse>
            .WithSuccess(response);
    }
}
