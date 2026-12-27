using Microsoft.EntityFrameworkCore;
using NttBankApi.Application.Features.Accounts.Common.Filters;
using NttBankApi.Domain.Accounts;
using NttBankApi.Infrastructure.Builders.Filters;
using NttBankApi.Infrastructure.Context;
using Shouldly;
using Xunit;

namespace NttBankApi.UnitTests.Infrastructure.Repositories.Accounts;

public sealed class AccountMappingTests
{
    // CA-02: a consulta gerada usa as colunas do banco; nenhuma conexão é aberta
    [Fact]
    public void Build_Ca02BothFilters_QueriesDatabaseColumns()
    {
        // Arrange
        using DefaultDbContext context = CreateContext();
        AccountPagedFilter filter = new() { CustomerId = "C1", AccountType = "savings" };

        // Act
        string sql = context.Set<Account>()
            .Where(AccountPagedFilterBuilder.Create(filter).Build())
            .ToQueryString();

        // Assert
        sql.ShouldContain("FROM bank.accounts");
        sql.ShouldContain("account_id");
        sql.ShouldContain("balance_usd");
        sql.ShouldContain("open_date");
        sql.ShouldContain("customer_id = ");
        sql.ShouldContain("account_type = ");
    }

    [Fact]
    public void Build_NoFilter_HasNoFilterCondition()
    {
        // Arrange
        using DefaultDbContext context = CreateContext();

        // Act
        string sql = context.Set<Account>()
            .Where(AccountPagedFilterBuilder.Create(new()).Build())
            .ToQueryString();

        // Assert
        sql.ShouldNotContain("WHERE");
    }

    [Fact]
    public void Configure_OpenDate_IsReadAndWrittenAsUtc()
    {
        // Arrange
        using DefaultDbContext context = CreateContext();
        var converter = context.Model.FindEntityType(typeof(Account))
            .ShouldNotBeNull()
            .FindProperty(nameof(Account.OpenDate))
            .ShouldNotBeNull()
            .GetValueConverter()
            .ShouldNotBeNull();
        DateTimeOffset local = new(2026, 1, 10, 9, 0, 0, TimeSpan.FromHours(-3));

        // Act
        object? stored = converter.ConvertToProvider(local);
        object? read = converter.ConvertFromProvider(stored);

        // Assert
        stored.ShouldBeOfType<DateTime>().Hour.ShouldBe(12);
        read.ShouldBeOfType<DateTimeOffset>().ShouldBe(local);
    }

    private static DefaultDbContext CreateContext()
    {
        DbContextOptions<DefaultDbContext> options =
            new DbContextOptionsBuilder<DefaultDbContext>()
                .UseNpgsql("Host=localhost")
                .UseSnakeCaseNamingConvention()
                .Options;

        return new DefaultDbContext(options);
    }
}
