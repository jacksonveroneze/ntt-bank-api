using System.Diagnostics.CodeAnalysis;
using JacksonVeroneze.NET.Pagination.Offset;

namespace NttBankApi.Application.Features.Accounts.Common.Filters;

[ExcludeFromCodeCoverage]
public sealed record AccountPagedFilter
{
    public string? CustomerId { get; init; }

    public string? AccountType { get; init; }

    public PaginationParameters? Pagination { get; init; }
}
