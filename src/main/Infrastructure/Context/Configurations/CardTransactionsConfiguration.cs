using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NttBankApi.Domain.Transactions;

namespace NttBankApi.Infrastructure.Context.Configurations;

internal sealed class CardTransactionsConfiguration
    : IEntityTypeConfiguration<CardTransactions>
{
    private const string Schema = "bank_schema";

    private const int MerchantCategoryMaxLength = 30;

    public void Configure(EntityTypeBuilder<CardTransactions> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        builder.ToTable("card_transactions", Schema);

        builder.HasKey(transaction => transaction.Id);

        builder.Property(transaction => transaction.Id)
            .HasColumnName("card_txn_id")
            .ValueGeneratedNever();

        builder.Property(transaction => transaction.CardId);

        builder.Property(transaction => transaction.TxnDate);

        builder.Property(transaction => transaction.MerchantCategory)
            .HasMaxLength(MerchantCategoryMaxLength);

        builder.Property(transaction => transaction.Amount)
            .HasPrecision(12, 2);

        builder.Property(transaction => transaction.IsFraud);
    }
}
