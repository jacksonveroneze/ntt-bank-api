using System.Linq.Expressions;
using System.Net;
using System.Net.Http.Headers;
using System.Reflection;
using System.Text.Json;
using JacksonVeroneze.NET.EntityFramework.Interfaces;
using JacksonVeroneze.NET.Pagination.Offset;
using JacksonVeroneze.NET.Pagination.Offset.Extensions;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using NttBankApi.ApiTests.Support;
using NttBankApi.Domain.Accounts;
using NttBankApi.Domain.Cards;
using NttBankApi.Domain.Customers;
using NttBankApi.Domain.Errors;
using NttBankApi.Infrastructure.Context;
using Shouldly;
using Xunit;

namespace NttBankApi.ApiTests.Endpoints.Customers.v1;

// os repositórios reais são executados; só o IEfCoreRepository é trocado por listas em memória
public sealed class GetCardsPagedEndpointTests : IDisposable
{
    private const string ReadScope = "cards.read";

    private const int CustomerId = 1;

    private const string AccountOwner = "1";

    private const string Path = "/v1/customers/1/cards";

    private readonly List<Customer> _customers = [];

    private readonly List<Account> _accounts = [];

    private readonly List<Card> _cards = [];

    private readonly Mock<IEfCoreRepository<Customer, DefaultDbContext>> _customerStore =
        new(MockBehavior.Strict);

    private readonly Mock<IEfCoreRepository<Account, DefaultDbContext>> _accountStore =
        new(MockBehavior.Strict);

    private readonly Mock<IEfCoreRepository<Card, DefaultDbContext>> _cardStore =
        new(MockBehavior.Strict);

    private readonly ApiWebApplicationFactory _baseFactory = new();

    private readonly WebApplicationFactory<Program> _factory;

    public GetCardsPagedEndpointTests()
    {
        SetupStores();

        _customers.Add(NewCustomer(CustomerId));

        _factory = _baseFactory.WithWebHostBuilder(builder =>
        {
            // nenhum teste pode alcançar um banco real
            builder.UseSetting("Database:ConnectionString", "Host=database.invalid");

            builder.ConfigureTestServices(services =>
            {
                services.AddSingleton(_customerStore.Object);
                services.AddSingleton(_accountStore.Object);
                services.AddSingleton(_cardStore.Object);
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
    public async Task GetCards_Ca01CardsInTwoAccounts_ReturnsFirstPageOrderedByIdAsync()
    {
        // Arrange
        _accounts.Add(NewAccount("ACC-1", AccountOwner));
        _accounts.Add(NewAccount("ACC-2", AccountOwner));
        _cards.Add(NewCard("CARD-3", "ACC-1"));
        _cards.Add(NewCard("CARD-1", "ACC-2"));
        _cards.Add(NewCard("CARD-2", "ACC-1"));

        // Act
        using JsonDocument body = await GetJsonAsync(Path);

        // Assert
        Ids(body).ShouldBe(["CARD-1", "CARD-2", "CARD-3"]);

        JsonElement first = body.RootElement.GetProperty("data")[0];
        first.GetProperty("accountId").GetString().ShouldBe("ACC-2");
        first.GetProperty("cardType").GetString().ShouldBe("debit");
        first.GetProperty("expirationDate").GetDateTimeOffset()
            .ShouldBe(DateTimeOffset.UnixEpoch);

        JsonElement pagination = body.RootElement.GetProperty("pagination");
        pagination.GetProperty("page").GetInt32().ShouldBe(1);
        pagination.GetProperty("pageSize").GetInt32().ShouldBe(20);
        pagination.GetProperty("totalElements").GetInt32().ShouldBe(3);
    }

    // CA-01
    [Fact]
    public async Task GetCards_Ca01SecondPage_ReturnsRequestedSliceAsync()
    {
        // Arrange
        _accounts.Add(NewAccount("ACC-1", AccountOwner));
        _cards.Add(NewCard("CARD-2", "ACC-1"));
        _cards.Add(NewCard("CARD-1", "ACC-1"));

        // Act
        using JsonDocument body = await GetJsonAsync(
            $"{Path}?page=2&pageSize=1&orderBy=id&order=Ascending");

        // Assert
        Ids(body).ShouldBe(["CARD-2"]);
        body.RootElement.GetProperty("pagination")
            .GetProperty("totalElements").GetInt32().ShouldBe(2);
    }

    // CA-02
    [Fact]
    public async Task GetCards_Ca02OtherCustomerAndOrphanCards_AreNotReturnedAsync()
    {
        // Arrange
        _accounts.Add(NewAccount("ACC-1", AccountOwner));
        _accounts.Add(NewAccount("ACC-9", "9"));
        _cards.Add(NewCard("CARD-1", "ACC-1"));
        _cards.Add(NewCard("CARD-2", "ACC-9"));
        _cards.Add(NewCard("CARD-3", null));

        // Act
        using JsonDocument body = await GetJsonAsync(Path);

        // Assert
        Ids(body).ShouldBe(["CARD-1"]);
    }

    // CA-03
    [Theory]
    [InlineData("9")]
    [InlineData(AccountOwner)]
    public async Task GetCards_Ca03NoAccountOrNoCard_ReturnsEmptyDataAsync(string accountOwner)
    {
        // Arrange
        _accounts.Add(NewAccount("ACC-1", accountOwner));
        _cards.Add(NewCard("CARD-1", "ACC-8"));
        _cards.Add(NewCard("CARD-2", null));

        // Act
        using JsonDocument body = await GetJsonAsync(Path);

        // Assert
        Ids(body).ShouldBeEmpty();
    }

    // CA-04
    [Theory]
    [InlineData(Path + "?pageSize=101")]
    [InlineData(Path + "?page=-1")]
    [InlineData(Path + "?orderBy=accountId")]
    [InlineData(Path + "?order=Descending")]
    public async Task GetCards_Ca04InvalidInput_ReturnsValidationProblemAsync(string path)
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

        _customerStore.Invocations.ShouldBeEmpty();
        _accountStore.Invocations.ShouldBeEmpty();
        _cardStore.Invocations.ShouldBeEmpty();
    }

    // CA-08
    [Theory]
    [InlineData("/v1/customers/%20/cards")]
    [InlineData("/v1/customers/abc/cards")]
    public async Task GetCards_Ca08NonNumericId_ReturnsNotFoundAsync(string path)
    {
        // Arrange
        using HttpClient client = CreateClient(ReadScope);

        // Act
        using HttpResponseMessage response = await client.GetAsync(
            new Uri(path, UriKind.Relative));

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
        _customerStore.Invocations.ShouldBeEmpty();
    }

    // CA-05
    [Fact]
    public async Task GetCards_Ca05UnknownCustomer_ReturnsNotFoundAsync()
    {
        // Arrange
        using HttpClient client = CreateClient(ReadScope);

        // Act
        using HttpResponseMessage response = await client.GetAsync(
            new Uri("/v1/customers/9/cards", UriKind.Relative));

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
        // o corpo leva só a mensagem de Customer.NotFound, não o código (ResultTranslator)
        (await response.Content.ReadAsStringAsync())
            .ShouldContain(DomainErrors.CustomerError.NotFound.Message);
    }

    // CA-06
    [Fact]
    public async Task GetCards_Ca06CardWithoutOptionalFields_OmitsThemAsync()
    {
        // Arrange
        _accounts.Add(NewAccount("ACC-1", AccountOwner));
        _cards.Add(Card.Create("CARD-1", "ACC-1", null, null).Value!);

        // Act
        using JsonDocument body = await GetJsonAsync(Path);

        // Assert
        body.RootElement.GetProperty("data")[0].EnumerateObject()
            .Select(property => property.Name)
            .ShouldBe(["id", "accountId"]);
    }

    // CA-07
    [Theory]
    [InlineData(null, HttpStatusCode.Unauthorized)]
    [InlineData("accounts.read", HttpStatusCode.Forbidden)]
    public async Task GetCards_Ca07NoPermission_IsRejectedAsync(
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

    private static Customer NewCustomer(int id)
    {
        Customer customer = Customer.Create("Synthetic Customer",
            null, null, null, null, null, null, null, null, null, null).Value!;

        return WithId(customer, id);
    }

    private static Account NewAccount(string id, string customerId)
    {
        return WithId(
            Account.Create(customerId, null, null, null).Value!, id);
    }

    private static Card NewCard(string id, string? accountId)
    {
        return Card.Create(id, accountId, "debit", DateTimeOffset.UnixEpoch).Value!;
    }

    // o id de Customer e Account vem do banco: não há como informá-lo pela factory
    private static TEntity WithId<TEntity, TKey>(TEntity entity, TKey id)
    {
        FieldInfo field = typeof(TEntity)
            .GetField("<Id>k__BackingField",
                BindingFlags.Instance | BindingFlags.NonPublic)
            .ShouldNotBeNull();

        field.SetValue(entity, id);

        return entity;
    }

    private static List<string?> Ids(JsonDocument body)
    {
        return body.RootElement.GetProperty("data")
            .EnumerateArray()
            .Select(item => item.GetProperty("id").GetString())
            .ToList();
    }

    private void SetupStores()
    {
        _customerStore
            .Setup(store => store.GetByIdAsync(
                It.IsAny<Expression<Func<Customer, bool>>>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((Expression<Func<Customer, bool>> expression, CancellationToken _) =>
                _customers.SingleOrDefault(expression.Compile()));

        _accountStore
            .Setup(store => store.GetAllAsync(
                It.IsAny<Expression<Func<Account, bool>>>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((Expression<Func<Account, bool>> expression, CancellationToken _) =>
                _accounts.Where(expression.Compile()).ToList());

        _cardStore
            .Setup(store => store.GetPagedAsync(
                It.IsAny<PaginationParameters>(),
                It.IsAny<Expression<Func<Card, bool>>>(),
                It.IsAny<Expression<Func<Card, string>>>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((
                PaginationParameters pagination,
                Expression<Func<Card, bool>> expression,
                Expression<Func<Card, string>> order,
                CancellationToken _) =>
            {
                Card[] matches = _cards
                    .Where(expression.Compile())
                    .OrderBy(order.Compile(), StringComparer.Ordinal)
                    .ToArray();

                return matches
                    .Skip((pagination.Page - 1) * pagination.PageSize)
                    .Take(pagination.PageSize)
                    .ToArray()
                    .ToPage(pagination, matches.Length);
            });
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
