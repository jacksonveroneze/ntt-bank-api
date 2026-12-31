using System.Linq.Expressions;
using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;
using JacksonVeroneze.NET.EntityFramework.Interfaces;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using NttBankApi.ApiTests.Support;
using NttBankApi.Domain.Cards;
using NttBankApi.Domain.Errors;
using NttBankApi.Domain.Transactions;
using NttBankApi.Infrastructure.Context;
using Shouldly;
using Xunit;

namespace NttBankApi.ApiTests.Endpoints.Cards.v1;

// os repositórios reais são executados; só o IEfCoreRepository é trocado por listas em memória
public sealed class GetCardTransactionsPagedEndpointTests : IDisposable
{
    private const string ReadScope = "card_transactions.read";

    private const int CardId = 1;

    private const string Path = "/v1/cards/1/transactions";

    private static readonly string[] AllFields =
    [
        "id", "cardId", "txnDate", "merchantCategory", "amount", "isFraud",
    ];

    private readonly List<Card> _cards = [];

    private readonly List<CardTransactions> _transactions = [];

    private readonly Mock<IEfCoreRepository<Card, DefaultDbContext>> _cardStore =
        new(MockBehavior.Strict);

    private readonly Mock<IEfCoreRepository<CardTransactions, DefaultDbContext>>
        _transactionStore = new(MockBehavior.Strict);

    private readonly ApiWebApplicationFactory _baseFactory = new();

    private readonly WebApplicationFactory<Program> _factory;

    public GetCardTransactionsPagedEndpointTests()
    {
        SetupStores();

        _cards.Add(NewCard(CardId));

        _factory = _baseFactory.WithWebHostBuilder(builder =>
        {
            // nenhum teste pode alcançar um banco real
            builder.UseSetting("Database:ConnectionString", "Host=database.invalid");

            builder.ConfigureTestServices(services =>
            {
                services.AddSingleton(_cardStore.Object);
                services.AddSingleton(_transactionStore.Object);
            });
        });
    }

    public void Dispose()
    {
        _factory.Dispose();
        _baseFactory.Dispose();
    }

    // CA-01
    [Fact]
    public async Task GetTransactions_Ca01CardTransactions_ReturnsAllFieldsAsync()
    {
        // Arrange
        _transactions.Add(NewTransaction(3_000_000_000, CardId, new DateOnly(2026, 1, 31)));

        // Act
        using JsonDocument body = await GetJsonAsync(Path);

        // Assert
        JsonElement first = body.RootElement.GetProperty("data")[0];
        first.EnumerateObject().Select(property => property.Name).ShouldBe(AllFields);
        first.GetProperty("id").GetInt64().ShouldBe(3_000_000_000);
        first.GetProperty("cardId").GetInt32().ShouldBe(CardId);
        first.GetProperty("txnDate").GetString().ShouldBe("2026-01-31");
        first.GetProperty("merchantCategory").GetString().ShouldBe("grocery");
        first.GetProperty("amount").GetDecimal().ShouldBe(10.50m);
        first.GetProperty("isFraud").GetInt16().ShouldBe((short)1);

        JsonElement pagination = body.RootElement.GetProperty("pagination");
        pagination.GetProperty("page").GetInt32().ShouldBe(1);
        pagination.GetProperty("pageSize").GetInt32().ShouldBe(20);
        pagination.GetProperty("totalElements").GetInt32().ShouldBe(1);
    }

    // CA-01
    [Fact]
    public async Task GetTransactions_Ca01ManyDates_ReturnsNewestFirstAndUndatedLastAsync()
    {
        // Arrange
        _transactions.Add(NewTransaction(1, CardId, null));
        _transactions.Add(NewTransaction(2, CardId, new DateOnly(2026, 1, 1)));
        _transactions.Add(NewTransaction(3, CardId, new DateOnly(2026, 3, 1)));
        _transactions.Add(NewTransaction(4, CardId, new DateOnly(2026, 1, 1)));
        _transactions.Add(NewTransaction(5, CardId, null));

        // Act
        using JsonDocument body = await GetJsonAsync(Path);

        // Assert
        Ids(body).ShouldBe([3, 4, 2, 5, 1]);
    }

    // CA-02
    [Theory]
    [InlineData(Path)]
    // a query não troca o cartão da rota
    [InlineData(Path + "?cardId=9")]
    public async Task GetTransactions_Ca02OtherCardAndOrphans_AreNotReturnedAsync(
        string path)
    {
        // Arrange
        _transactions.Add(NewTransaction(1, CardId, new DateOnly(2026, 1, 1)));
        _transactions.Add(NewTransaction(2, 9, new DateOnly(2026, 1, 1)));
        _transactions.Add(NewTransaction(3, null, new DateOnly(2026, 1, 1)));

        // Act
        using JsonDocument body = await GetJsonAsync(path);

        // Assert
        Ids(body).ShouldBe([1]);
    }

    // CA-03
    [Theory]
    [InlineData(Path)]
    [InlineData(Path + "?from=2027-01-01")]
    public async Task GetTransactions_Ca03NothingToReturn_ReturnsEmptyDataAsync(string path)
    {
        // Arrange
        _transactions.Add(NewTransaction(1, 9, new DateOnly(2027, 1, 1)));

        // Act
        using JsonDocument body = await GetJsonAsync(path);

        // Assert
        Ids(body).ShouldBeEmpty();
    }

    // CA-04
    [Theory]
    [InlineData("?from=2026-01-02", new long[] { 3, 2 })]
    [InlineData("?to=2026-01-02", new long[] { 2, 1 })]
    [InlineData("?from=2026-01-02&to=2026-01-02", new long[] { 2 })]
    public async Task GetTransactions_Ca04Period_ReturnsInclusiveRangeAsync(
        string query, long[] expected)
    {
        // Arrange
        _transactions.Add(NewTransaction(1, CardId, new DateOnly(2026, 1, 1)));
        _transactions.Add(NewTransaction(2, CardId, new DateOnly(2026, 1, 2)));
        _transactions.Add(NewTransaction(3, CardId, new DateOnly(2026, 1, 3)));
        _transactions.Add(NewTransaction(4, CardId, null));

        // Act
        using JsonDocument body = await GetJsonAsync(Path + query);

        // Assert
        Ids(body).ShouldBe(expected);
    }

    // CA-05
    [Theory]
    [InlineData(Path + "?from=abc")]
    [InlineData(Path + "?from=31/13/2026")]
    [InlineData(Path + "?to=abc")]
    public async Task GetTransactions_Ca05InvalidDate_ReturnsBadRequestAsync(string path)
    {
        // Arrange
        using HttpClient client = CreateClient(ReadScope);

        // Act
        using HttpResponseMessage response = await client.GetAsync(
            new Uri(path, UriKind.Relative));

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        _cardStore.Invocations.ShouldBeEmpty();
        _transactionStore.Invocations.ShouldBeEmpty();
    }

    // CA-06
    [Fact]
    public async Task GetTransactions_Ca06NonNumericId_ReturnsNotFoundAsync()
    {
        // Arrange
        using HttpClient client = CreateClient(ReadScope);

        // Act
        using HttpResponseMessage response = await client.GetAsync(
            new Uri("/v1/cards/abc/transactions", UriKind.Relative));

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
        _cardStore.Invocations.ShouldBeEmpty();
        _transactionStore.Invocations.ShouldBeEmpty();
    }

    // CA-06
    [Fact]
    public async Task GetTransactions_Ca06UnknownCard_ReturnsNotFoundAsync()
    {
        // Arrange
        using HttpClient client = CreateClient(ReadScope);

        // Act
        using HttpResponseMessage response = await client.GetAsync(
            new Uri("/v1/cards/9/transactions", UriKind.Relative));

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
        (await response.Content.ReadAsStringAsync())
            .ShouldContain(DomainErrors.CardError.NotFound.Message);
        _transactionStore.Invocations.ShouldBeEmpty();
    }

    // CA-07
    [Fact]
    public async Task GetTransactions_Ca07EmptyOptionalFields_OmitsThemAsync()
    {
        // Arrange
        _transactions.Add(new CardTransactions { Id = 1, CardId = CardId });

        // Act
        using JsonDocument body = await GetJsonAsync(Path);

        // Assert
        body.RootElement.GetProperty("data")[0].EnumerateObject()
            .Select(property => property.Name)
            .ShouldBe(["id", "cardId"]);
    }

    // CA-08
    [Theory]
    [InlineData("?page=2&pageSize=1", new long[] { 2 }, 3)]
    [InlineData("?page=2&pageSize=1&from=2026-01-02", new long[] { 2 }, 2)]
    [InlineData("?page=2147483647&pageSize=100", new long[0], 3)]
    public async Task GetTransactions_Ca08Page_ReturnsSliceAndFilteredTotalAsync(
        string query, long[] expected, int total)
    {
        // Arrange
        _transactions.Add(NewTransaction(1, CardId, new DateOnly(2026, 1, 1)));
        _transactions.Add(NewTransaction(2, CardId, new DateOnly(2026, 1, 2)));
        _transactions.Add(NewTransaction(3, CardId, new DateOnly(2026, 1, 3)));

        // Act
        using JsonDocument body = await GetJsonAsync(Path + query);

        // Assert
        Ids(body).ShouldBe(expected);
        body.RootElement.GetProperty("pagination")
            .GetProperty("totalElements").GetInt32().ShouldBe(total);
    }

    // CA-09
    [Theory]
    [InlineData(Path + "?pageSize=101")]
    [InlineData(Path + "?page=-1")]
    [InlineData(Path + "?from=2026-01-02&to=2026-01-01")]
    public async Task GetTransactions_Ca09InvalidInput_ReturnsValidationProblemAsync(
        string path)
    {
        // Arrange
        using HttpClient client = CreateClient(ReadScope);

        // Act
        using HttpResponseMessage response = await client.GetAsync(
            new Uri(path, UriKind.Relative));

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);

        using JsonDocument body = JsonDocument.Parse(
            await response.Content.ReadAsStringAsync());
        body.RootElement.GetProperty("errors").EnumerateObject().ShouldHaveSingleItem();

        _cardStore.Invocations.ShouldBeEmpty();
        _transactionStore.Invocations.ShouldBeEmpty();
    }

    // CA-10
    [Theory]
    [InlineData(null, HttpStatusCode.Unauthorized)]
    [InlineData("cards.read", HttpStatusCode.Forbidden)]
    [InlineData("transactions.read", HttpStatusCode.Forbidden)]
    public async Task GetTransactions_Ca10NoPermission_IsRejectedAsync(
        string? scope, HttpStatusCode expected)
    {
        // Arrange
        using HttpClient client = scope is null
            ? _factory.CreateClient()
            : CreateClient(scope);

        // Act
        using HttpResponseMessage response = await client.GetAsync(
            new Uri(Path, UriKind.Relative));

        // Assert
        response.StatusCode.ShouldBe(expected);
    }

    private static Card NewCard(int id)
    {
        return new Card
        {
            Id = id,
            CustomerId = 3,
            AccountId = 1,
            CardType = "credit",
            IssueDate = new DateOnly(2020, 1, 31),
            ExpiryDate = new DateOnly(2030, 1, 31),
            CreditLimit = 10.50m,
            Status = "active",
        };
    }

    private static CardTransactions NewTransaction(
        long id, int? cardId, DateOnly? txnDate)
    {
        return new CardTransactions
        {
            Id = id,
            CardId = cardId,
            TxnDate = txnDate,
            MerchantCategory = "grocery",
            Amount = 10.50m,
            IsFraud = 1,
        };
    }

    private static List<long> Ids(JsonDocument body)
    {
        return body.RootElement.GetProperty("data")
            .EnumerateArray()
            .Select(item => item.GetProperty("id").GetInt64())
            .ToList();
    }

    private void SetupStores()
    {
        _cardStore
            .Setup(store => store.GetByIdAsync(
                It.IsAny<Expression<Func<Card, bool>>>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((Expression<Func<Card, bool>> expression, CancellationToken _) =>
                _cards.SingleOrDefault(expression.Compile()));

        _transactionStore
            .Setup(store => store.DbSet)
            .Returns(InMemoryDbSet.Create(_transactions));
    }

    private async Task<JsonDocument> GetJsonAsync(string path)
    {
        using HttpClient client = CreateClient(ReadScope);
        using HttpResponseMessage response = await client.GetAsync(
            new Uri(path, UriKind.Relative));

        response.StatusCode.ShouldBe(HttpStatusCode.OK);

        return JsonDocument.Parse(await response.Content.ReadAsStringAsync());
    }

    private HttpClient CreateClient(string scope)
    {
        HttpClient client = _factory.CreateClient();

        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", _baseFactory.CreateToken(scope));

        return client;
    }
}
