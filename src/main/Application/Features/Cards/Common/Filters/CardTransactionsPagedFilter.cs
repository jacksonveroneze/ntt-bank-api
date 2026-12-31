using System.Diagnostics.CodeAnalysis;
using JacksonVeroneze.NET.Pagination.Offset;

namespace NttBankApi.Application.Features.Cards.Common.Filters;

[ExcludeFromCodeCoverage]
public sealed record CardTransactionsPagedFilter
{
    public int CardId { get; init; }

    public DateOnly? FromDate { get; init; }

    public DateOnly? ToDate { get; init; }

    public PaginationParameters? Pagination { get; init; }
}
