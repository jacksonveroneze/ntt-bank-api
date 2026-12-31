namespace NttBankApi.Application.Features.Accounts.Common.Models;

public sealed record AccountResponse(
    int Id,
    int? CustomerId,
    int? BranchId,
    string? AccountType,
    decimal? Balance,
    DateOnly? OpenDate,
    string? Status);
