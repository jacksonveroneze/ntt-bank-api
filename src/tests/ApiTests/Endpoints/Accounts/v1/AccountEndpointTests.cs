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
using NttBankApi.Infrastructure.Context;
using Shouldly;
using Xunit;

namespace NttBankApi.ApiTests.Endpoints.Accounts.v1;

// o repositório real é executado; só o IEfCoreRepository é trocado por uma lista em memória
public sealed class AccountEndpointTests : IDisposable
{
    private const string ReadScope = "accounts.read";

    private static readonly string[] AllFields =
    [
        "id", "customerId", "branchId", "accountType", "balance", "openDate", "status",
    ];

    private readonly List<Account> _accounts = [];

    private readonly Mock<IEfCoreRepository<Account, DefaultDbContext>> _store =
        new(MockBehavior.Strict);

    private readonly ApiWebApplicationFactory _baseFactory = new();

    private readonly WebApplicationFactory<Program> _factory;

    public AccountEndpointTests()
    {
        SetupStore();

        _factory = _baseFactory.WithWebHostBuilder(builder =>
        {
            // nenhum teste pode alcançar um banco real
            builder.UseSetting("Database:ConnectionString", "Host=database.invalid");

            builder.ConfigureTestServices(services =>
            {
                services.AddSingleton(_store.Object);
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
    public async Task GetPaged_Ca02NoFilter_ReturnsAllFieldsOrderedByNumericIdAsync()
    {
        // Arrange
        _accounts.Add(FullAccount(10, 1, "savings"));
        _accounts.Add(FullAccount(2, 1, "savings"));

        // Act
        using JsonDocument body = await GetJsonAsync("/v1/accounts");

        // Assert
        Ids(body).ShouldBe([2, 10]);
        body.RootElement.GetProperty("data")[0].EnumerateObject()
            .Select(property => property.Name)
            .ShouldBe(AllFields);
        JsonElement pagination = body.RootElement.GetProperty("pagination");
        pagination.GetProperty("page").GetInt32().ShouldBe(1);
        pagination.GetProperty("pageSize").GetInt32().ShouldBe(20);
    }

    // CA-03
    [Theory]
    [InlineData("?customerId=1", new[] { 1, 2 })]
    [InlineData("?accountType=checking", new[] { 2, 3 })]
    [InlineData("?customerId=1&accountType=checking", new[] { 2 })]
    [InlineData("?customerId=9", new int[0])]
    public async Task GetPaged_Ca03Filters_ReturnOnlyExactMatchesAsync(
        string query, int[] expected)
    {
        // Arrange
        _accounts.Add(FullAccount(1, 1, "savings"));
        _accounts.Add(FullAccount(2, 1, "checking"));
        _accounts.Add(FullAccount(3, 2, "checking"));

        // Act
        using JsonDocument body = await GetJsonAsync($"/v1/accounts{query}");

        // Assert
        Ids(body).ShouldBe(expected);
    }

    // CA-04
    [Theory]
    [InlineData("?pageSize=101")]
    [InlineData("?page=-1")]
    [InlineData("?orderBy=openDate")]
    [InlineData("?order=Descending")]
    [InlineData("?customerId=")]
    [InlineData("?customerId=%20")]
    [InlineData("?customerId=abc")]
    [InlineData("?customerId=0")]
    [InlineData("?accountType=%20")]
    [InlineData("?accountType=1234567890123456789012345678901")]
    public async Task GetPaged_Ca04InvalidInput_ReturnsBadRequestAsync(string query)
    {
        // Arrange
        using HttpClient client = CreateClient(ReadScope);

        // Act
        using HttpResponseMessage response = await client.GetAsync(
            new Uri($"/v1/accounts{query}", UriKind.Relative));

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        _store.Invocations.ShouldBeEmpty();
    }

    // CA-05
    [Fact]
    public async Task GetById_Ca05ExistingAccount_ReturnsAllFieldsAsync()
    {
        // Arrange
        _accounts.Add(FullAccount(1, 7, "savings"));

        // Act
        using JsonDocument body = await GetJsonAsync("/v1/accounts/1");

        // Assert
        JsonElement data = body.RootElement.GetProperty("data");
        data.GetProperty("id").GetInt32().ShouldBe(1);
        data.GetProperty("customerId").GetInt32().ShouldBe(7);
        data.GetProperty("branchId").GetInt32().ShouldBe(3);
        data.GetProperty("accountType").GetString().ShouldBe("savings");
        data.GetProperty("balance").GetDecimal().ShouldBe(10.50m);
        data.GetProperty("openDate").GetString().ShouldBe("2020-01-31");
        data.GetProperty("status").GetString().ShouldBe("active");
    }

    // CA-06
    [Theory]
    [InlineData("/v1/accounts/9")]
    [InlineData("/v1/accounts/abc")]
    public async Task GetById_Ca06UnknownOrNonNumericId_ReturnsNotFoundAsync(string path)
    {
        // Arrange
        using HttpClient client = CreateClient(ReadScope);

        // Act
        using HttpResponseMessage response = await client.GetAsync(
            new Uri(path, UriKind.Relative));

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    // CA-07
    [Fact]
    public async Task GetById_Ca07OnlyId_OmitsEmptyFieldsAsync()
    {
        // Arrange
        _accounts.Add(WithId(
            Account.Create(null, null, null, null, null, null).Value!, 2));

        // Act
        using JsonDocument body = await GetJsonAsync("/v1/accounts/2");

        // Assert
        body.RootElement.GetProperty("data").EnumerateObject()
            .ShouldHaveSingleItem().Name.ShouldBe("id");
    }

    // CA-08
    [Theory]
    [InlineData("/v1/accounts", null, HttpStatusCode.Unauthorized)]
    [InlineData("/v1/accounts/1", null, HttpStatusCode.Unauthorized)]
    [InlineData("/v1/accounts", "customers.read", HttpStatusCode.Forbidden)]
    [InlineData("/v1/accounts/1", "customers.read", HttpStatusCode.Forbidden)]
    public async Task Get_Ca08NoPermission_IsRejectedAsync(
        string path, string? scope, HttpStatusCode expected)
    {
        // Arrange
        using HttpClient client = scope is null
            ? _factory.CreateClient()
            : CreateClient(scope);

        // Act
        using HttpResponseMessage response = await client.GetAsync(
            new Uri(path, UriKind.Relative));

        // Assert
        response.StatusCode.ShouldBe(expected);
    }

    private static Account FullAccount(int id, int customerId, string accountType)
    {
        Account account = Account.Create(
            customerId, 3, accountType, 10.50m,
            new DateOnly(2020, 1, 31), "active").Value!;

        return WithId(account, id);
    }

    // o id vem do banco: não há como informá-lo pela factory
    private static Account WithId(Account account, int id)
    {
        FieldInfo field = typeof(Account)
            .GetField("<Id>k__BackingField",
                BindingFlags.Instance | BindingFlags.NonPublic)
            .ShouldNotBeNull();

        field.SetValue(account, id);

        return account;
    }

    private static List<int> Ids(JsonDocument body)
    {
        return body.RootElement.GetProperty("data")
            .EnumerateArray()
            .Select(item => item.GetProperty("id").GetInt32())
            .ToList();
    }

    private void SetupStore()
    {
        _store
            .Setup(store => store.GetByIdAsync(
                It.IsAny<Expression<Func<Account, bool>>>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((Expression<Func<Account, bool>> expression, CancellationToken _) =>
                _accounts.SingleOrDefault(expression.Compile()));

        _store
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
