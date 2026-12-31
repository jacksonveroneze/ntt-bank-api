using System.Data;
using System.Data.Common;
using JacksonVeroneze.NET.EntityFramework.Interfaces;
using JacksonVeroneze.NET.Pagination.Offset;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Moq;
using NttBankApi.Application.Features.Transactions.Common.Filters;
using NttBankApi.Domain.Transactions;
using NttBankApi.Infrastructure.Context;
using NttBankApi.Infrastructure.Repositories.Transactions;
using Shouldly;
using Xunit;

namespace NttBankApi.UnitTests.Infrastructure.Repositories;

public sealed class AccountTransactionsRepositoryTests
{
    // CA-01: em memória os nulos já ficam por último; só o SQL mostra a regra do PostgreSQL
    [Fact]
    public async Task GetPagedAsync_Ca01AnyFilter_OrdersUndatedLastInSqlAsync()
    {
        // Arrange
        SqlRecorder recorder = new();

        DbContextOptions<DefaultDbContext> options =
            new DbContextOptionsBuilder<DefaultDbContext>()
                .UseNpgsql("Host=database.invalid")
                .UseSnakeCaseNamingConvention()
                .AddInterceptors(recorder, new NoConnection())
                .Options;

        await using DefaultDbContext context = new(options);

        Mock<IEfCoreRepository<AccountTransactions, DefaultDbContext>> store = new();
        store.Setup(item => item.DbSet)
            .Returns(context.Set<AccountTransactions>());

        AccountTransactionsRepository repository = new(store.Object);

        AccountTransactionsPagedFilter filter = new()
        {
            AccountId = 1,
            Pagination = new PaginationParameters(2, 20),
        };

        // Act
        await repository.GetPagedAsync(filter, CancellationToken.None);

        // Assert
        recorder.Commands[^1].ShouldContain(
            "ORDER BY t.txn_date IS NOT NULL DESC, t.txn_date DESC, t.transaction_id DESC");
    }

    private sealed class NoConnection : DbConnectionInterceptor
    {
        public override ValueTask<InterceptionResult> ConnectionOpeningAsync(
            DbConnection connection,
            ConnectionEventData eventData,
            InterceptionResult result,
            CancellationToken cancellationToken = default)
        {
            return ValueTask.FromResult(InterceptionResult.Suppress());
        }
    }

    // guarda o SQL e responde sem banco: zero na contagem, nenhuma linha na página
    private sealed class SqlRecorder : DbCommandInterceptor
    {
        public List<string> Commands { get; } = [];

        public override ValueTask<InterceptionResult<DbDataReader>> ReaderExecutingAsync(
            DbCommand command,
            CommandEventData eventData,
            InterceptionResult<DbDataReader> result,
            CancellationToken cancellationToken = default)
        {
            Commands.Add(command.CommandText);

            using DataTable table = new();
            table.Columns.Add("value", typeof(int));

            if (Commands.Count == 1)
            {
                table.Rows.Add(0);
            }

            return ValueTask.FromResult(
                InterceptionResult<DbDataReader>.SuppressWithResult(table.CreateDataReader()));
        }
    }
}
