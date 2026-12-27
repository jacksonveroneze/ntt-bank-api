using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;
using JacksonVeroneze.NET.Pagination.Offset;
using JacksonVeroneze.NET.Pagination.Offset.Extensions;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using NttBankApi.ApiTests.Support;
using NttBankApi.Application.Abstractions.Repositories.Customers;
using NttBankApi.Application.Features.Customers.Common.Filters;
using NttBankApi.Domain.Customers;
using NttBankApi.Domain.Enums;
using NttBankApi.Domain.ValueObjects;
using Shouldly;
using Xunit;
using JacksonPage = JacksonVeroneze.NET.Pagination.Offset.Page<NttBankApi.Domain.Customers.Customer>;

namespace NttBankApi.ApiTests.Endpoints.Customers.v1;

public sealed class GetCustomersPagedEndpointTests : IDisposable
{
    private const string ReadScope = "customers.read";

    private readonly InMemoryCustomerRepository _repository = new();

    private readonly ApiWebApplicationFactory _baseFactory = new();

    private readonly WebApplicationFactory<Program> _factory;

    public GetCustomersPagedEndpointTests()
    {
        _factory = _baseFactory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureTestServices(services =>
            {
                services.AddSingleton<ICustomerRepository>(_repository);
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
    public async Task GetPaged_Ca01NoQueryString_ReturnsRecordsWithDefaultPaginationAsync()
    {
        // Arrange
        _repository.Add("ana@example.com");
        _repository.Add("bia@example.com");
        using HttpClient client = CreateClient(ReadScope);

        // Act
        using HttpResponseMessage response = await GetAsync(client, string.Empty);

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        using JsonDocument body = JsonDocument.Parse(
            await response.Content.ReadAsStringAsync());
        body.RootElement.GetProperty("data").GetArrayLength().ShouldBe(2);
        JsonElement first = body.RootElement.GetProperty("data")[0];
        first.GetProperty("name").GetString().ShouldBe("Cliente Teste");
        first.GetProperty("email").GetString().ShouldBe("ana@example.com");
        JsonElement pagination = body.RootElement.GetProperty("pagination");
        pagination.GetProperty("page").GetInt32().ShouldBe(1);
        pagination.GetProperty("pageSize").GetInt32().ShouldBe(20);
    }

    // CA-02
    [Fact]
    public async Task GetPaged_Ca02NoRecords_ReturnsEmptyDataAsync()
    {
        // Arrange
        using HttpClient client = CreateClient(ReadScope);

        // Act
        using HttpResponseMessage response = await GetAsync(client, string.Empty);

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        using JsonDocument body = JsonDocument.Parse(
            await response.Content.ReadAsStringAsync());
        body.RootElement.GetProperty("data").GetArrayLength().ShouldBe(0);
    }

    // CA-03
    [Fact]
    public async Task GetPaged_Ca03Filters_ReachTheRepositoryAsync()
    {
        // Arrange
        using HttpClient client = CreateClient(ReadScope);

        // Act
        using HttpResponseMessage response = await GetAsync(
            client, "?gender=Female&status=Active");

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        CustomerPagedFilter filter = _repository.Filters.ShouldHaveSingleItem();
        filter.Gender.ShouldBe(Gender.Female);
        filter.Status.ShouldBe(CustomerStatus.Active);
    }

    // CA-04
    [Theory]
    [InlineData("?pageSize=101")]
    [InlineData("?page=-1")]
    [InlineData("?orderBy=x")]
    public async Task GetPaged_Ca04InvalidInput_ReturnsBadRequestAsync(string query)
    {
        // Arrange
        using HttpClient client = CreateClient(ReadScope);

        // Act
        using HttpResponseMessage response = await GetAsync(client, query);

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        _repository.Filters.ShouldBeEmpty();
    }

    // CA-05
    [Fact]
    public async Task GetPaged_Ca05NoCredential_ReturnsUnauthorizedAsync()
    {
        // Arrange
        using HttpClient client = _factory.CreateClient();

        // Act
        using HttpResponseMessage response = await GetAsync(client, string.Empty);

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
        _repository.Filters.ShouldBeEmpty();
    }

    // CA-06
    [Fact]
    public async Task GetPaged_Ca06OnlyDeleteScope_ReturnsForbiddenAsync()
    {
        // Arrange
        using HttpClient client = CreateClient("customers.delete");

        // Act
        using HttpResponseMessage response = await GetAsync(client, string.Empty);

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.Forbidden);
        _repository.Filters.ShouldBeEmpty();
    }

    private static Task<HttpResponseMessage> GetAsync(HttpClient client, string query)
    {
        return client.GetAsync(new Uri($"/v1/customers{query}", UriKind.Relative));
    }

    private HttpClient CreateClient(string scope)
    {
        HttpClient client = _factory.CreateClient();

        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", _baseFactory.CreateToken(scope));

        return client;
    }

    private sealed class InMemoryCustomerRepository : ICustomerRepository
    {
        private readonly List<Customer> _customers = [];

        private readonly List<CustomerPagedFilter> _filters = [];

        public IReadOnlyList<CustomerPagedFilter> Filters => _filters;

        public void Add(string email)
        {
            _customers.Add(Customer.Create("Cliente Teste", Email.Create(email).Value!,
                "Test City", "TS", new DateOnly(2026, 1, 10), Gender.Female,
                DateTimeOffset.UnixEpoch).Value!);
        }

        public Task<JacksonPage> GetPagedAsync(
            CustomerPagedFilter filter, CancellationToken cancellationToken)
        {
            _filters.Add(filter);

            PaginationParameters pagination = filter.Pagination.ShouldNotBeNull();

            return Task.FromResult(
                _customers.ToArray().ToPage(pagination, _customers.Count));
        }

        public Task<Customer?> GetByIdAsync(int id, CancellationToken cancellationToken)
        {
            throw new NotSupportedException();
        }

        public Task<bool> DeleteByIdAsync(int id, CancellationToken cancellationToken)
        {
            throw new NotSupportedException();
        }
    }
}
