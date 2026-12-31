using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NttBankApi.Domain.Accounts;

namespace NttBankApi.Infrastructure.Context.Configurations;

internal sealed class AccountConfiguration : IEntityTypeConfiguration<Account>
{
    private const string Schema = "bank_schema";

    private const int AccountTypeMaxLength = 30;

    private const int StatusMaxLength = 20;

    public void Configure(EntityTypeBuilder<Account> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        builder.ToTable("accounts", Schema);

        builder.HasKey(account => account.Id);

        builder.Property(account => account.Id)
            .HasColumnName("account_id")
            .ValueGeneratedNever();

        builder.Property(account => account.CustomerId);

        builder.Property(account => account.BranchId);

        builder.Property(account => account.AccountType)
            .HasMaxLength(AccountTypeMaxLength);

        builder.Property(account => account.Balance)
            .HasPrecision(14, 2);

        builder.Property(account => account.OpenDate);

        builder.Property(account => account.Status)
            .HasMaxLength(StatusMaxLength);
    }
}
