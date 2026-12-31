namespace NttBankApi.Domain.Transactions;

public sealed class AccountTransactions
{
    public long Id { get; init; }

    public int? AccountId { get; init; }

    public DateOnly? TxnDate { get; init; }

    public string? TxnType { get; init; }

    public decimal? Amount { get; init; }

    public string? Channel { get; init; }

    public string? MerchantCategory { get; init; }
}
