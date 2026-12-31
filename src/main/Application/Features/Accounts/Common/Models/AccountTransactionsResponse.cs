namespace NttBankApi.Application.Features.Accounts.Common.Models;

public sealed record AccountTransactionsResponse(
    long Id,
    int? AccountId,
    DateOnly? TxnDate,
    string? TxnType,
    decimal? Amount,
    string? Channel,
    string? MerchantCategory);
