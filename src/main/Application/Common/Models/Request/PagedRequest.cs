using JacksonVeroneze.NET.Pagination.Enums;

namespace NttBankApi.Application.Common.Models.Request;

public abstract record PagedRequest
{
    private const int DefaultPage = 1;

    private const int DefaultPageSize = 20;

    private readonly string? _orderBy;

    private readonly SortDirection? _order;

    protected PagedRequest(
        string defaultOrderBy,
        SortDirection defaultOrder)
    {
        ArgumentException.ThrowIfNullOrEmpty(defaultOrderBy);

        _orderBy = defaultOrderBy;
        _order = defaultOrder;

        Page = DefaultPage;
        PageSize = DefaultPageSize;
    }

    public int? Page { get; init; }

    public int? PageSize { get; init; }

    public string? OrderBy
    {
        get => _orderBy;
        init => _orderBy = value ?? _orderBy;
    }

    public SortDirection? Order
    {
        get => _order;
        init => _order = value ?? _order;
    }
}
