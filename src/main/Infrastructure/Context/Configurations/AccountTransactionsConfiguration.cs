using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NttBankApi.Domain.Transactions;

namespace NttBankApi.Infrastructure.Context.Configurations;

internal sealed class AccountTransactionsConfiguration
    : IEntityTypeConfiguration<AccountTransactions>
{
    private const string Schema = "bank_schema";

    private const int TxnTypeMaxLength = 30;

    private const int ChannelMaxLength = 30;

    private const int MerchantCategoryMaxLength = 30;

    public void Configure(EntityTypeBuilder<AccountTransactions> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        builder.ToTable("transactions", Schema);

        builder.HasKey(transaction => transaction.Id);

        builder.Property(transaction => transaction.Id)
            .HasColumnName("transaction_id")
            .ValueGeneratedNever();

        builder.Property(transaction => transaction.AccountId);

        builder.Property(transaction => transaction.TxnDate);

        builder.Property(transaction => transaction.TxnType)
            .HasMaxLength(TxnTypeMaxLength);

        builder.Property(transaction => transaction.Amount)
            .HasPrecision(12, 2);

        builder.Property(transaction => transaction.Channel)
            .HasMaxLength(ChannelMaxLength);

        builder.Property(transaction => transaction.MerchantCategory)
            .HasMaxLength(MerchantCategoryMaxLength);
    }
}
