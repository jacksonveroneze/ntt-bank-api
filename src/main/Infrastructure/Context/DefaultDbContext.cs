using System.Diagnostics.CodeAnalysis;
using Microsoft.EntityFrameworkCore;
using NttBankApi.Infrastructure.Context.Configurations;

namespace NttBankApi.Infrastructure.Context;

[ExcludeFromCodeCoverage]
public class DefaultDbContext(
    DbContextOptions<DefaultDbContext> options)
    : DbContext(options)
{
    private const string Schema = "bank";

    protected override void OnModelCreating(
        ModelBuilder modelBuilder)
    {
        ArgumentNullException.ThrowIfNull(modelBuilder);

        modelBuilder.HasDefaultSchema(Schema);

        modelBuilder.ApplyConfiguration(new CustomerConfiguration());
        modelBuilder.ApplyConfiguration(new AccountConfiguration());
        modelBuilder.ApplyConfiguration(new CardConfiguration());
        modelBuilder.ApplyConfiguration(new AccountTransactionsConfiguration());
        modelBuilder.ApplyConfiguration(new CardTransactionsConfiguration());
        modelBuilder.ApplyConfiguration(new BranchConfiguration());
    }
}
