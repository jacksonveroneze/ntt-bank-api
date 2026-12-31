using System.Diagnostics.CodeAnalysis;
using JacksonVeroneze.NET.Pagination.Offset;

namespace NttBankApi.Application.Features.Transactions.Common.Filters;

[ExcludeFromCodeCoverage]
public sealed record AccountTransactionsPagedFilter
{
    public int AccountId { get; init; }

    public DateOnly? FromDate { get; init; }

    public DateOnly? ToDate { get; init; }

    public PaginationParameters? Pagination { get; init; }
}
