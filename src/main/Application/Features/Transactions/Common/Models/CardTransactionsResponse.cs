namespace NttBankApi.Application.Features.Transactions.Common.Models;

public sealed record CardTransactionsResponse(
    long Id,
    int? CardId,
    DateOnly? TxnDate,
    string? MerchantCategory,
    decimal? Amount,
    short? IsFraud);
