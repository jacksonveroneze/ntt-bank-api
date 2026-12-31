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
using NttBankApi.Domain.Customers;
using NttBankApi.Domain.Errors;
using NttBankApi.Infrastructure.Context;
using Shouldly;
using Xunit;

namespace NttBankApi.ApiTests.Endpoints.Customers.v1;

// os repositórios reais são executados; só o IEfCoreRepository é trocado por listas em memória
public sealed class GetAccountsPagedEndpointTests : IDisposable
{
    private const string ReadScope = "accounts.read";

    private const int CustomerId = 1;

    private const string Path = "/v1/customers/1/accounts";

    private static readonly string[] AllFields =
    [
        "id", "customerId", "branchId", "accountType", "balance", "openDate", "status",
    ];

    private readonly List<Customer> _customers = [];

    private readonly List<Account> _accounts = [];

    private readonly Mock<IEfCoreRepository<Customer, DefaultDbContext>> _customerStore =
        new(MockBehavior.Strict);

    private readonly Mock<IEfCoreRepository<Account, DefaultDbContext>> _accountStore =
        new(MockBehavior.Strict);

    private readonly ApiWebApplicationFactory _baseFactory = new();

    private readonly WebApplicationFactory<Program> _factory;

    public GetAccountsPagedEndpointTests()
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
    public async Task GetAccounts_Ca01CustomerAccounts_ReturnsAllFieldsOrderedByNumericIdAsync()
    {
        // Arrange
        _accounts.Add(NewAccount(10, CustomerId));
        _accounts.Add(NewAccount(2, CustomerId));
        _accounts.Add(NewAccount(3, CustomerId));

        // Act
        using JsonDocument body = await GetJsonAsync(Path);

        // Assert
        Ids(body).ShouldBe([2, 3, 10]);

        JsonElement first = body.RootElement.GetProperty("data")[0];
        first.EnumerateObject().Select(property => property.Name).ShouldBe(AllFields);
        first.GetProperty("customerId").GetInt32().ShouldBe(CustomerId);
        first.GetProperty("branchId").GetInt32().ShouldBe(3);
        first.GetProperty("accountType").GetString().ShouldBe("savings");
        first.GetProperty("balance").GetDecimal().ShouldBe(10.50m);
        first.GetProperty("openDate").GetString().ShouldBe("2020-01-31");
        first.GetProperty("status").GetString().ShouldBe("active");

        JsonElement pagination = body.RootElement.GetProperty("pagination");
        pagination.GetProperty("page").GetInt32().ShouldBe(1);
        pagination.GetProperty("pageSize").GetInt32().ShouldBe(20);
        pagination.GetProperty("totalElements").GetInt32().ShouldBe(3);
    }

    // CA-01
    [Fact]
    public async Task GetAccounts_Ca01SecondPage_ReturnsRequestedSliceAsync()
    {
        // Arrange
        _accounts.Add(NewAccount(2, CustomerId));
        _accounts.Add(NewAccount(1, CustomerId));

        // Act
        using JsonDocument body = await GetJsonAsync(
            $"{Path}?page=2&pageSize=1&orderBy=id&order=Ascending");

        // Assert
        Ids(body).ShouldBe([2]);
        body.RootElement.GetProperty("pagination")
            .GetProperty("totalElements").GetInt32().ShouldBe(2);
    }

    // CA-01
    [Fact]
    public async Task GetAccounts_Ca01AccountWithoutOptionalFields_OmitsThemAsync()
    {
        // Arrange
        _accounts.Add(WithId(
            Account.Create(CustomerId, null, null, null, null, null).Value!, 2));

        // Act
        using JsonDocument body = await GetJsonAsync(Path);

        // Assert
        body.RootElement.GetProperty("data")[0].EnumerateObject()
            .Select(property => property.Name)
            .ShouldBe(["id", "customerId"]);
    }

    // CA-02
    [Theory]
    [InlineData(Path)]
    // a query não troca o cliente da rota
    [InlineData(Path + "?customerId=9")]
    public async Task GetAccounts_Ca02OtherCustomerAndOrphanAccounts_AreNotReturnedAsync(
        string path)
    {
        // Arrange
        _accounts.Add(NewAccount(1, CustomerId));
        _accounts.Add(NewAccount(2, 9));
        _accounts.Add(NewAccount(3, null));

        // Act
        using JsonDocument body = await GetJsonAsync(path);

        // Assert
        Ids(body).ShouldBe([1]);
    }

    // CA-03
    [Fact]
    public async Task GetAccounts_Ca03CustomerWithoutAccounts_ReturnsEmptyDataAsync()
    {
        // Arrange
        _accounts.Add(NewAccount(1, 9));
        _accounts.Add(NewAccount(2, null));

        // Act
        using JsonDocument body = await GetJsonAsync(Path);

        // Assert
        Ids(body).ShouldBeEmpty();
    }

    // CA-04
    [Theory]
    [InlineData(Path + "?pageSize=101")]
    [InlineData(Path + "?page=-1")]
    [InlineData(Path + "?orderBy=openDate")]
    [InlineData(Path + "?order=Descending")]
    public async Task GetAccounts_Ca04InvalidInput_ReturnsValidationProblemAsync(string path)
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
    }

    // CA-05
    [Theory]
    [InlineData("/v1/customers/%20/accounts")]
    [InlineData("/v1/customers/abc/accounts")]
    public async Task GetAccounts_Ca05NonNumericId_ReturnsNotFoundAsync(string path)
    {
        // Arrange
        using HttpClient client = CreateClient(ReadScope);

        // Act
        using HttpResponseMessage response = await client.GetAsync(
            new Uri(path, UriKind.Relative));

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
        _customerStore.Invocations.ShouldBeEmpty();
        _accountStore.Invocations.ShouldBeEmpty();
    }

    // CA-05
    [Fact]
    public async Task GetAccounts_Ca05UnknownCustomer_ReturnsNotFoundAsync()
    {
        // Arrange
        using HttpClient client = CreateClient(ReadScope);

        // Act
        using HttpResponseMessage response = await client.GetAsync(
            new Uri("/v1/customers/9/accounts", UriKind.Relative));

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
        // o corpo leva só a mensagem de Customer.NotFound, não o código (ResultTranslator)
        (await response.Content.ReadAsStringAsync())
            .ShouldContain(DomainErrors.CustomerError.NotFound.Message);
        _accountStore.Invocations.ShouldBeEmpty();
    }

    // CA-06
    [Theory]
    [InlineData(null, HttpStatusCode.Unauthorized)]
    [InlineData("customers.read", HttpStatusCode.Forbidden)]
    public async Task GetAccounts_Ca06NoPermission_IsRejectedAsync(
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

    // CA-07
    [Theory]
    [InlineData("/v1/accounts")]
    [InlineData("/v1/accounts?customerId=1")]
    public async Task GetAccounts_Ca07FormerListing_ReturnsNotFoundAsync(string path)
    {
        // Arrange
        using HttpClient client = CreateClient(ReadScope);

        // Act
        using HttpResponseMessage response = await client.GetAsync(
            new Uri(path, UriKind.Relative));

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    private static Customer NewCustomer(int id)
    {
        Customer customer = Customer.Create("Synthetic Customer",
            null, null, null, null, null, null, null, null, null, null).Value!;

        return WithId(customer, id);
    }

    private static Account NewAccount(int id, int? customerId)
    {
        Account account = Account.Create(
            customerId, 3, "savings", 10.50m,
            new DateOnly(2020, 1, 31), "active").Value!;

        return WithId(account, id);
    }

    // o id vem do banco: não há como informá-lo pela factory
    private static TEntity WithId<TEntity>(TEntity entity, int id)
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

        _accountStore
            .Setup(store => store.GetPagedAsync(
                It.IsAny<PaginationParameters>(),
                It.IsAny<Expression<Func<Account, bool>>>(),
                It.IsAny<Expression<Func<Account, int>>>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((
                PaginationParameters pagination,
                Expression<Func<Account, bool>> expression,
                Expression<Func<Account, int>> order,
                CancellationToken _) =>
            {
                Account[] matches = _accounts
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
