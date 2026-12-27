using JacksonVeroneze.NET.Result;

namespace NttBankApi.Domain.ValueObjects;

public sealed record Money
{
    private const int CurrencyLength = 3;

    private static readonly Error CurrencyInvalid =
        Error.Create("Money.CurrencyInvalid",
            "Currency must have exactly 3 letters.");

    public decimal Amount { get; }

    public string Currency { get; }

    private Money(decimal amount, string currency)
    {
        Amount = amount;
        Currency = currency;
    }

    public static Result<Money> Create(decimal amount, string currency)
    {
        if (currency is null
            || currency.Length != CurrencyLength
            || !currency.All(char.IsAsciiLetter))
        {
            return Result<Money>.FromInvalid(CurrencyInvalid);
        }

        return Result<Money>.WithSuccess(
            new Money(amount, currency.ToUpperInvariant()));
    }

    // saldo é dado financeiro: não vai para log (CONST-004)
    public override string ToString()
    {
        return "***";
    }
}
