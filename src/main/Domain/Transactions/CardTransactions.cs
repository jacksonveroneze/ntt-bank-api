using JacksonVeroneze.NET.Result;

namespace NttBankApi.Domain.Transactions;

public sealed class CardTransactions
{
    public long Id { get; }

    public int? CardId { get; }

    public DateOnly? TxnDate { get; }

    public string? MerchantCategory { get; }

    public decimal? Amount { get; }

    public short? IsFraud { get; }

    private CardTransactions(
        long id, int? cardId, DateOnly? txnDate,
        string? merchantCategory, decimal? amount, short? isFraud)
    {
        Id = id;
        CardId = cardId;
        TxnDate = txnDate;
        MerchantCategory = merchantCategory;
        Amount = amount;
        IsFraud = isFraud;
    }

    public static Result<CardTransactions> Create(
        long id, int? cardId, DateOnly? txnDate,
        string? merchantCategory, decimal? amount, short? isFraud)
    {
        return Result<CardTransactions>.WithSuccess(
            new CardTransactions(id, cardId, txnDate,
                merchantCategory, amount, isFraud));
    }
}
