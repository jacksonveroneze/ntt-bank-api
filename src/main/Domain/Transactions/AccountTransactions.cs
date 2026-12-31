using JacksonVeroneze.NET.Result;

namespace NttBankApi.Domain.Transactions;

public sealed class AccountTransactions
{
    public long Id { get; }

    public int? AccountId { get; }

    public DateOnly? TxnDate { get; }

    public string? TxnType { get; }

    public decimal? Amount { get; }

    public string? Channel { get; }

    public string? MerchantCategory { get; }

    private AccountTransactions(
        long id, int? accountId, DateOnly? txnDate, string? txnType,
        decimal? amount, string? channel, string? merchantCategory)
    {
        Id = id;
        AccountId = accountId;
        TxnDate = txnDate;
        TxnType = txnType;
        Amount = amount;
        Channel = channel;
        MerchantCategory = merchantCategory;
    }

    public static Result<AccountTransactions> Create(
        long id, int? accountId, DateOnly? txnDate, string? txnType,
        decimal? amount, string? channel, string? merchantCategory)
    {
        return Result<AccountTransactions>.WithSuccess(
            new AccountTransactions(id, accountId, txnDate, txnType,
                amount, channel, merchantCategory));
    }
}
