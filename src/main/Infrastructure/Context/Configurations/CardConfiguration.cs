using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NttBankApi.Domain.Cards;

namespace NttBankApi.Infrastructure.Context.Configurations;

internal sealed class CardConfiguration : IEntityTypeConfiguration<Card>
{
    private const string Schema = "bank_schema";

    private const int CardTypeMaxLength = 30;

    private const int StatusMaxLength = 20;

    public void Configure(EntityTypeBuilder<Card> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        builder.ToTable("cards", Schema);

        builder.HasKey(card => card.Id);

        builder.Property(card => card.Id)
            .HasColumnName("card_id")
            .ValueGeneratedNever();

        builder.Property(card => card.CustomerId);

        builder.Property(card => card.AccountId);

        builder.Property(card => card.CardType)
            .HasMaxLength(CardTypeMaxLength);

        builder.Property(card => card.IssueDate);

        builder.Property(card => card.ExpiryDate);

        builder.Property(card => card.CreditLimit)
            .HasPrecision(12, 2);

        builder.Property(card => card.Status)
            .HasMaxLength(StatusMaxLength);
    }
}
