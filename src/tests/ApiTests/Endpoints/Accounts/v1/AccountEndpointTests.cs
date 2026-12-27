using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;
using JacksonVeroneze.NET.Pagination.Offset;
using JacksonVeroneze.NET.Pagination.Offset.Extensions;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using NttBankApi.ApiTests.Support;
using NttBankApi.Application.Abstractions.Repositories.Accounts;
using NttBankApi.Application.Features.Accounts.Common.Filters;
using NttBankApi.Domain.Accounts;
using NttBankApi.Domain.ValueObjects;
using Shouldly;
using Xunit;
using AccountPage = JacksonVeroneze.NET.Pagination.Offset.Page<NttBankApi.Domain.Accounts.Account>;

namespace NttBankApi.ApiTests.Endpoints.Accounts.v1;

public sealed class AccountEndpointTests : IDisposable
{
    private const string ReadScope = "accounts.read";

    private readonly InMemoryAccountRepository _repository = new();

    private readonly ApiWebApplicationFactory _baseFactory = new();

    private readonly WebApplicationFactory<Program> _factory;

    public AccountEndpointTests()
    {
        _factory = _baseFactory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureTestServices(services =>
            {
                services.AddSingleton<IAccountRepository>(_repository);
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
    public async Task GetPaged_Ca01NoFilter_ReturnsAccountsWithDefaultPaginationAsync()
    {
        // Arrange
        _repository.Accounts.Add(FullAccount("A1"));

        // Act
        using JsonDocument body = await GetJsonAsync("/v1/accounts");

        // Assert
        JsonElement first = body.RootElement.GetProperty("data")[0];
        first.GetProperty("id").GetString().ShouldBe("A1");
        first.GetProperty("balanceUsd").GetDecimal().ShouldBe(10.50m);
        JsonElement pagination = body.RootElement.GetProperty("pagination");
        pagination.GetProperty("page").GetInt32().ShouldBe(1);
        pagination.GetProperty("pageSize").GetInt32().ShouldBe(20);
    }

    // CA-02
    [Fact]
    public async Task GetPaged_Ca02Filters_ReachTheRepositoryAsync()
    {
        // Act
        using JsonDocument body = await GetJsonAsync(
            "/v1/accounts?customerId=C1&accountType=savings");

        // Assert
        AccountPagedFilter filter = _repository.Filters.ShouldHaveSingleItem();
        filter.CustomerId.ShouldBe("C1");
        filter.AccountType.ShouldBe("savings");
    }

    // CA-03
    [Fact]
    public async Task GetPaged_Ca03NoResult_ReturnsEmptyDataAsync()
    {
        // Act
        using JsonDocument body = await GetJsonAsync("/v1/accounts?customerId=none");

        // Assert
        body.RootElement.GetProperty("data").GetArrayLength().ShouldBe(0);
    }

    // CA-04
    [Theory]
    [InlineData("?pageSize=101")]
    [InlineData("?page=-1")]
    [InlineData("?orderBy=openDate")]
    [InlineData("?order=Descending")]
    [InlineData("?customerId=")]
    [InlineData("?accountType=%20")]
    [InlineData("?customerId=123456789012345678901")]
    public async Task GetPaged_Ca04InvalidInput_ReturnsBadRequestAsync(string query)
    {
        // Arrange
        using HttpClient client = CreateClient(ReadScope);

        // Act
        using HttpResponseMessage response = await client.GetAsync(
            new Uri($"/v1/accounts{query}", UriKind.Relative));

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        _repository.Filters.ShouldBeEmpty();
    }

    // CA-05
    [Fact]
    public async Task GetById_Ca05ExistingAccount_ReturnsAllFieldsAsync()
    {
        // Arrange
        _repository.Accounts.Add(FullAccount("A1"));

        // Act
        using JsonDocument body = await GetJsonAsync("/v1/accounts/A1");

        // Assert
        JsonElement data = body.RootElement.GetProperty("data");
        data.GetProperty("id").GetString().ShouldBe("A1");
        data.GetProperty("customerId").GetString().ShouldBe("C1");
        data.GetProperty("accountType").GetString().ShouldBe("savings");
        data.GetProperty("balanceUsd").GetDecimal().ShouldBe(10.50m);
        data.GetProperty("openDate").GetDateTimeOffset()
            .ShouldBe(DateTimeOffset.UnixEpoch);
    }

    // CA-06
    [Fact]
    public async Task GetById_Ca06UnknownId_ReturnsNotFoundAsync()
    {
        // Arrange
        using HttpClient client = CreateClient(ReadScope);

        // Act
        using HttpResponseMessage response = await client.GetAsync(
            new Uri("/v1/accounts/none", UriKind.Relative));

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    // CA-07
    [Fact]
    public async Task GetById_Ca07OnlyId_OmitsEmptyFieldsAsync()
    {
        // Arrange
        _repository.Accounts.Add(Account.Create("A2", null, null, null, null).Value!);

        // Act
        using JsonDocument body = await GetJsonAsync("/v1/accounts/A2");

        // Assert
        body.RootElement.GetProperty("data").EnumerateObject()
            .ShouldHaveSingleItem().Name.ShouldBe("id");
    }

    // CA-08
    [Theory]
    [InlineData("/v1/accounts", null, HttpStatusCode.Unauthorized)]
    [InlineData("/v1/accounts/A1", null, HttpStatusCode.Unauthorized)]
    [InlineData("/v1/accounts", "customers.read", HttpStatusCode.Forbidden)]
    [InlineData("/v1/accounts/A1", "customers.read", HttpStatusCode.Forbidden)]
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

    private static Account FullAccount(string id)
    {
        return Account.Create(id, "C1", "savings",
            Money.Create(10.50m, "USD").Value, DateTimeOffset.UnixEpoch).Value!;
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

    private sealed class InMemoryAccountRepository : IAccountRepository
    {
        public List<Account> Accounts { get; } = [];

        public List<AccountPagedFilter> Filters { get; } = [];

        public Task<Account?> GetByIdAsync(string id, CancellationToken cancellationToken)
        {
            return Task.FromResult(Accounts.Find(account => string.Equals(account.Id, id, StringComparison.Ordinal)));
        }

        public Task<AccountPage> GetPagedAsync(
            AccountPagedFilter filter, CancellationToken cancellationToken)
        {
            Filters.Add(filter);

            PaginationParameters pagination = filter.Pagination.ShouldNotBeNull();

            return Task.FromResult(
                Accounts.ToArray().ToPage(pagination, Accounts.Count));
        }
    }
}
