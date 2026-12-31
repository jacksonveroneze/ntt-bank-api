using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NttBankApi.Domain.Cards;

namespace NttBankApi.Infrastructure.Context.Configurations;

internal sealed class CardConfiguration : IEntityTypeConfiguration<Card>
{
    private const int TextMaxLength = 20;

    public void Configure(EntityTypeBuilder<Card> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        builder.ToTable("cards");

        builder.HasKey(card => card.Id);

        builder.Property(card => card.Id)
            .HasColumnName("card_id")
            .HasMaxLength(TextMaxLength);

        builder.Property(card => card.AccountId)
            .HasColumnName("account_id")
            .HasMaxLength(TextMaxLength);

        builder.Property(card => card.CardType)
            .HasColumnName("card_type")
            .HasMaxLength(TextMaxLength);

        // a coluna não guarda fuso: o valor é tratado como UTC (CONV-060)
        builder.Property(card => card.ExpirationDate)
            .HasColumnName("expiration_date")
            .HasColumnType("timestamp without time zone")
            .HasConversion(
                date => date == null
                    ? (DateTime?)null
                    : DateTime.SpecifyKind(date.Value.UtcDateTime, DateTimeKind.Unspecified),
                value => value == null
                    ? (DateTimeOffset?)null
                    : new DateTimeOffset(DateTime.SpecifyKind(value.Value, DateTimeKind.Utc)));
    }
}
