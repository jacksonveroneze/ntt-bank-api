using JacksonVeroneze.NET.Pagination.Offset;
using NttBankApi.Application.Features.Cards.Common.Filters;
using NttBankApi.Domain.Cards;

namespace NttBankApi.Application.Abstractions.Repositories.Cards;

public interface ICardRepository
{
    Task<Card?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken);

    Task<Page<Card>> GetPagedAsync(
        CardPagedFilter filter,
        CancellationToken cancellationToken);
}
