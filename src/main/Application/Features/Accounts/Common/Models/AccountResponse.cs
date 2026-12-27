namespace NttBankApi.Application.Features.Accounts.Common.Models;

public sealed record AccountResponse(
    string Id,
    string? CustomerId,
    string? AccountType,
    decimal? BalanceUsd,
    DateTimeOffset? OpenDate);
