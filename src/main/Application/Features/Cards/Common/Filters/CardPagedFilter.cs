using System.Diagnostics.CodeAnalysis;
using JacksonVeroneze.NET.Pagination.Offset;

namespace NttBankApi.Application.Features.Cards.Common.Filters;

[ExcludeFromCodeCoverage]
public sealed record CardPagedFilter
{
    public IReadOnlyCollection<string>? AccountIds { get; init; }

    public PaginationParameters? Pagination { get; init; }
}
