using System.Linq.Expressions;
using JacksonVeroneze.NET.EntityFramework.Interfaces;
using JacksonVeroneze.NET.Pagination.Offset;
using NttBankApi.Application.Abstractions.Repositories.Cards;
using NttBankApi.Application.Features.Cards.Common.Filters;
using NttBankApi.Domain.Cards;
using NttBankApi.Infrastructure.Builders.Filters;
using NttBankApi.Infrastructure.Context;

namespace NttBankApi.Infrastructure.Repositories.Cards;

public sealed class CardRepository(
    IEfCoreRepository<Card, DefaultDbContext> efRepository) : ICardRepository
{
    public Task<Card?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken)
    {
        return efRepository.GetByIdAsync(
            filter => filter.Id == id, cancellationToken);
    }

    public Task<Page<Card>> GetPagedAsync(
        CardPagedFilter filter,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(filter);

        PaginationParameters pagination = filter.Pagination
            ?? throw new ArgumentException(
                "Pagination is required.", nameof(filter));

        Expression<Func<Card, bool>> expression =
            CardPagedFilterBuilder.Create(filter).Build();

        return efRepository.GetPagedAsync(
            pagination,
            expression,
            card => card.Id,
            cancellationToken);
    }
}
