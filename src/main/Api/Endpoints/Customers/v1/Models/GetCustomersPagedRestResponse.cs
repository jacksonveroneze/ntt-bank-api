using NttBankApi.Application.Common.Models.Response;
using NttBankApi.Application.Features.Customers.Common.Models;

namespace NttBankApi.Api.Endpoints.Customers.v1.Models;

public sealed record GetCustomersPagedRestResponse
    : PagedResponse<List<CustomerResponse>>;
