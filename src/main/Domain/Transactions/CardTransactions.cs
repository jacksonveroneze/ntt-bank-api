namespace NttBankApi.Domain.Transactions;

public sealed class CardTransactions
{
    public long Id { get; init; }

    public int? CardId { get; init; }

    public DateOnly? TxnDate { get; init; }

    public string? MerchantCategory { get; init; }

    public decimal? Amount { get; init; }

    public short? IsFraud { get; init; }
}
