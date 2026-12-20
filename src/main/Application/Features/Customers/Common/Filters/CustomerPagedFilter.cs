using System.Diagnostics.CodeAnalysis;
using JacksonVeroneze.NET.Pagination.Offset;
using NttBankApi.Domain.Enums;

namespace NttBankApi.Application.Features.Customers.Common.Filters;

[ExcludeFromCodeCoverage]
public sealed record CustomerPagedFilter
{
    public Gender? Gender { get; init; }

    public CustomerStatus? Status { get; init; }

    public PaginationParameters? Pagination { get; init; }
}
