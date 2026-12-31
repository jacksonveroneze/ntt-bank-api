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

    private const int AccountId = 7;

    private const string Path = "/v1/customers/1/cards";

    private readonly List<Customer> _customers = [];

    private readonly List<Card> _cards = [];

    private readonly Mock<IEfCoreRepository<Customer, DefaultDbContext>> _customerStore =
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
                services.AddSingleton(_cardStore.Object);
            });
        });
    }

    public void Dispose()
    {
        _factory.Dispose();
        _baseFactory.Dispose();
    }

    // CA-02
    [Fact]
    public async Task GetCards_Ca02CustomerCards_ReturnsAllColumnsOrderedByNumericIdAsync()
    {
        // Arrange
        _cards.Add(NewCard(10, CustomerId));
        _cards.Add(NewCard(2, CustomerId));
        _cards.Add(NewCard(3, CustomerId));

        // Act
        using JsonDocument body = await GetJsonAsync(Path);

        // Assert
        Ids(body).ShouldBe([2, 3, 10]);

        JsonElement first = body.RootElement.GetProperty("data")[0];
        first.GetProperty("customerId").GetInt32().ShouldBe(CustomerId);
        first.GetProperty("accountId").GetInt32().ShouldBe(AccountId);
        first.GetProperty("cardType").GetString().ShouldBe("debit");
        first.GetProperty("issueDate").GetString().ShouldBe("2020-01-31");
        first.GetProperty("expiryDate").GetString().ShouldBe("2030-01-31");
        first.GetProperty("creditLimit").GetDecimal().ShouldBe(1234.56m);
        first.GetProperty("status").GetString().ShouldBe("active");

        JsonElement pagination = body.RootElement.GetProperty("pagination");
        pagination.GetProperty("page").GetInt32().ShouldBe(1);
        pagination.GetProperty("pageSize").GetInt32().ShouldBe(20);
        pagination.GetProperty("totalElements").GetInt32().ShouldBe(3);
    }

    // CA-05
    [Fact]
    public async Task GetCards_Ca05SecondPage_ReturnsRequestedSliceAsync()
    {
        // Arrange
        _cards.Add(NewCard(2, CustomerId));
        _cards.Add(NewCard(1, CustomerId));

        // Act
        using JsonDocument body = await GetJsonAsync(
            $"{Path}?page=2&pageSize=1&orderBy=id&order=Ascending");

        // Assert
        Ids(body).ShouldBe([2]);
        body.RootElement.GetProperty("pagination")
            .GetProperty("totalElements").GetInt32().ShouldBe(2);
    }

    // CA-03
    [Fact]
    public async Task GetCards_Ca03OtherCustomerAndOrphanCards_AreNotReturnedAsync()
    {
        // Arrange
        _cards.Add(NewCard(1, CustomerId));
        _cards.Add(NewCard(2, 9));
        _cards.Add(NewCard(3, null));

        // Act
        using JsonDocument body = await GetJsonAsync(Path);

        // Assert
        Ids(body).ShouldBe([1]);
    }

    // CA-03
    [Fact]
    public async Task GetCards_Ca03CustomerWithoutCards_ReturnsEmptyDataAsync()
    {
        // Arrange
        _cards.Add(NewCard(1, 9));
        _cards.Add(NewCard(2, null));

        // Act
        using JsonDocument body = await GetJsonAsync(Path);

        // Assert
        Ids(body).ShouldBeEmpty();
    }

    // CA-05
    [Theory]
    [InlineData(Path + "?pageSize=101")]
    [InlineData(Path + "?page=-1")]
    [InlineData(Path + "?orderBy=accountId")]
    [InlineData(Path + "?order=Descending")]
    public async Task GetCards_Ca05InvalidInput_ReturnsValidationProblemAsync(string path)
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
        _cardStore.Invocations.ShouldBeEmpty();
    }

    // CA-05
    [Theory]
    [InlineData("/v1/customers/%20/cards")]
    [InlineData("/v1/customers/abc/cards")]
    public async Task GetCards_Ca05NonNumericId_ReturnsNotFoundAsync(string path)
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

    // CA-04
    [Fact]
    public async Task GetCards_Ca04CardWithoutOptionalFields_OmitsThemAsync()
    {
        // Arrange
        _cards.Add(Card.Create(
            1, CustomerId, null, null, null, null, null, null).Value!);

        // Act
        using JsonDocument body = await GetJsonAsync(Path);

        // Assert
        body.RootElement.GetProperty("data")[0].EnumerateObject()
            .Select(property => property.Name)
            .ShouldBe(["id", "customerId"]);
    }

    // CA-05
    [Theory]
    [InlineData(null, HttpStatusCode.Unauthorized)]
    [InlineData("accounts.read", HttpStatusCode.Forbidden)]
    public async Task GetCards_Ca05NoPermission_IsRejectedAsync(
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

    private static Card NewCard(int id, int? customerId)
    {
        return Card.Create(
            id, customerId, AccountId, "debit",
            new DateOnly(2020, 1, 31), new DateOnly(2030, 1, 31),
            1234.56m, "active").Value!;
    }

    // o id de Customer vem do banco: não há como informá-lo pela factory
    private static TEntity WithId<TEntity, TKey>(TEntity entity, TKey id)
    {
        FieldInfo field = typeof(TEntity)
            .GetField("<Id>k__BackingField",
                BindingFlags.Instance | BindingFlags.NonPublic)
            .ShouldNotBeNull();

        field.SetValue(entity, id);

        return entity;
    }

    private static List<int> Ids(JsonDocument body)
    {
        return body.RootElement.GetProperty("data")
            .EnumerateArray()
            .Select(item => item.GetProperty("id").GetInt32())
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

        _cardStore
            .Setup(store => store.GetPagedAsync(
                It.IsAny<PaginationParameters>(),
                It.IsAny<Expression<Func<Card, bool>>>(),
                It.IsAny<Expression<Func<Card, int>>>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((
                PaginationParameters pagination,
                Expression<Func<Card, bool>> expression,
                Expression<Func<Card, int>> order,
                CancellationToken _) =>
            {
                Card[] matches = _cards
                    .Where(expression.Compile())
                    .OrderBy(order.Compile())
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
