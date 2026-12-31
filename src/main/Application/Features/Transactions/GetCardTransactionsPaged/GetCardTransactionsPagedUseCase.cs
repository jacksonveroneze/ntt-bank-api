using JacksonVeroneze.NET.Pagination.Offset;
using MapsterMapper;
using NttBankApi.Application.Abstractions.Repositories.Cards;
using NttBankApi.Application.Abstractions.Repositories.Transactions;
using NttBankApi.Application.Features.Transactions.Common.Filters;
using NttBankApi.Domain.Errors;
using NttBankApi.Domain.Transactions;
using Result = JacksonVeroneze.NET.Result;

namespace NttBankApi.Application.Features.Transactions.GetCardTransactionsPaged;

public sealed class GetCardTransactionsPagedUseCase(
    IMapper mapper,
    ICardRepository cardRepository,
    ICardTransactionsRepository transactionsRepository) : IGetCardTransactionsPagedUseCase
{
    public async Task<Result.Result<GetCardTransactionsPagedResponse>> ExecuteAsync(
        GetCardTransactionsPagedRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        var card = await cardRepository
            .GetByIdAsync(request.CardId, cancellationToken);

        if (card is null)
        {
            return Result.Result<GetCardTransactionsPagedResponse>
                .FromNotFound(DomainErrors.CardError.NotFound);
        }

        var filter = mapper
            .Map<GetCardTransactionsPagedRequest, CardTransactionsPagedFilter>(request);

        var page = await transactionsRepository
            .GetPagedAsync(filter, cancellationToken);

        var response = mapper
            .Map<Page<CardTransactions>, GetCardTransactionsPagedResponse>(page);

        return Result.Result<GetCardTransactionsPagedResponse>
            .WithSuccess(response);
    }
}
