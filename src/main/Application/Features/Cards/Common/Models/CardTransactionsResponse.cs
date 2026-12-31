namespace NttBankApi.Application.Features.Cards.Common.Models;

public sealed record CardTransactionsResponse(
    long Id,
    int? CardId,
    DateOnly? TxnDate,
    string? MerchantCategory,
    decimal? Amount,
    short? IsFraud);
