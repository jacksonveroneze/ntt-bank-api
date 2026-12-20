namespace NttBankApi.Application.Common.Models.Response;

public abstract record PagedResponse<TType>
    : DataResponse<TType>
{
    public PageInfoResponse? Pagination { get; init; }
}
