using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NttBankApi.Domain.Accounts;
using NttBankApi.Domain.ValueObjects;

namespace NttBankApi.Infrastructure.Context.Configurations;

internal sealed class AccountConfiguration : IEntityTypeConfiguration<Account>
{
    private const int TextMaxLength = 20;

    private const string Currency = "USD";

    public void Configure(EntityTypeBuilder<Account> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        builder.ToTable("accounts");

        builder.HasKey(account => account.Id);

        builder.Property(account => account.Id)
            .HasColumnName("account_id")
            .HasMaxLength(TextMaxLength);

        builder.Property(account => account.CustomerId)
            .HasMaxLength(TextMaxLength);

        builder.Property(account => account.AccountType)
            .HasMaxLength(TextMaxLength);

        builder.Property(account => account.Balance)
            .HasColumnName("balance_usd")
            .HasPrecision(12, 2)
            .HasConversion(
                money => money == null ? (decimal?)null : money.Amount,
                value => value == null ? null : ToMoney(value.Value));

        // a coluna não guarda fuso: o valor é tratado como UTC (CONV-060)
        builder.Property(account => account.OpenDate)
            .HasColumnType("timestamp without time zone")
            .HasConversion(
                date => date == null
                    ? (DateTime?)null
                    : DateTime.SpecifyKind(date.Value.UtcDateTime, DateTimeKind.Unspecified),
                value => value == null
                    ? (DateTimeOffset?)null
                    : new DateTimeOffset(DateTime.SpecifyKind(value.Value, DateTimeKind.Utc)));
    }

    private static Money ToMoney(decimal amount)
    {
        return Money.Create(amount, Currency).Value
            ?? throw new InvalidOperationException("The stored balance is invalid.");
    }
}
