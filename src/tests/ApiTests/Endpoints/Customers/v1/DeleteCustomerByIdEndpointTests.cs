using System.Globalization;
using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;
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

public sealed class DeleteCustomerByIdEndpointTests : IDisposable
{
    private const string DeleteScope = "customers.delete";

    private readonly InMemoryCustomerRepository _repository = new([1, 2]);

    private readonly ApiWebApplicationFactory _baseFactory = new();

    private readonly WebApplicationFactory<Program> _factory;

    public DeleteCustomerByIdEndpointTests()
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
    public async Task Delete_Ca01ExistingCustomer_ReturnsNoContentAndRemovesRecordAsync()
    {
        // Arrange
        using HttpClient client = CreateClient(DeleteScope);

        // Act
        using HttpResponseMessage response = await client.DeleteAsync(
            new Uri("/v1/customers/1", UriKind.Relative));

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.NoContent);
        (await response.Content.ReadAsStringAsync()).ShouldBeEmpty();
        _repository.Ids.ShouldNotContain(1);
        _repository.Ids.ShouldContain(2);
    }

    // CA-02
    [Fact]
    public async Task Delete_Ca02UnknownId_ReturnsNotFoundProblemAndKeepsRecordsAsync()
    {
        // Arrange
        using HttpClient client = CreateClient(DeleteScope);

        // Act
        using HttpResponseMessage response = await client.DeleteAsync(
            new Uri("/v1/customers/999", UriKind.Relative));

        // Assert
        await AssertNotFoundProblemAsync(response);
        _repository.Ids.OrderBy(id => id).ShouldBe([1, 2]);
    }

    // CA-03
    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task Delete_Ca03ZeroOrNegativeId_CallsUseCaseAndReturnsNotFoundAsync(int id)
    {
        // Arrange
        using HttpClient client = CreateClient(DeleteScope);

        // Act
        using HttpResponseMessage response = await client.DeleteAsync(new Uri(
            string.Create(CultureInfo.InvariantCulture, $"/v1/customers/{id}"),
            UriKind.Relative));

        // Assert
        await AssertNotFoundProblemAsync(response);
        _repository.GetCalls.ShouldBe([id]);
    }

    // CA-04
    [Theory]
    [InlineData("/v1/customers/abc")]
    [InlineData("/v1/customers/2147483648")]
    public async Task Delete_Ca04IdOutsideRouteConstraint_ReturnsNotFoundWithoutCallingUseCaseAsync(
        string path)
    {
        // Arrange
        using HttpClient client = CreateClient(DeleteScope);

        // Act
        using HttpResponseMessage response = await client.DeleteAsync(
            new Uri(path, UriKind.Relative));

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
        _repository.GetCalls.ShouldBeEmpty();
        _repository.DeleteCalls.ShouldBeEmpty();
    }

    // CA-05
    [Fact]
    public async Task Delete_Ca05RepeatedDelete_ReturnsNotFoundOnSecondCallAsync()
    {
        // Arrange
        using HttpClient client = CreateClient(DeleteScope);
        using HttpResponseMessage first = await client.DeleteAsync(
            new Uri("/v1/customers/1", UriKind.Relative));

        // Act
        using HttpResponseMessage second = await client.DeleteAsync(
            new Uri("/v1/customers/1", UriKind.Relative));

        // Assert
        first.StatusCode.ShouldBe(HttpStatusCode.NoContent);
        await AssertNotFoundProblemAsync(second);
    }

    // CA-06
    [Fact]
    public async Task Delete_Ca06NoCredential_ReturnsUnauthorizedAndRemovesNothingAsync()
    {
        // Arrange
        using HttpClient client = _factory.CreateClient();

        // Act
        using HttpResponseMessage response = await client.DeleteAsync(
            new Uri("/v1/customers/1", UriKind.Relative));

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
        _repository.DeleteCalls.ShouldBeEmpty();
        _repository.Ids.OrderBy(id => id).ShouldBe([1, 2]);
    }

    // CA-07
    [Fact]
    public async Task Delete_Ca07OnlyReadScope_ReturnsForbiddenAndRemovesNothingAsync()
    {
        // Arrange
        using HttpClient client = CreateClient("customers.read");

        // Act
        using HttpResponseMessage response = await client.DeleteAsync(
            new Uri("/v1/customers/1", UriKind.Relative));

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.Forbidden);
        _repository.DeleteCalls.ShouldBeEmpty();
        _repository.Ids.OrderBy(id => id).ShouldBe([1, 2]);
    }

    private static async Task AssertNotFoundProblemAsync(HttpResponseMessage response)
    {
        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
        response.Content.Headers.ContentType!.MediaType.ShouldBe("application/problem+json");
        string content = await response.Content.ReadAsStringAsync();
        content.ShouldNotContain("Customer.NotFound");
        using JsonDocument body = JsonDocument.Parse(content);
        JsonElement errors = body.RootElement.GetProperty("errors");
        errors.EnumerateObject().ShouldHaveSingleItem().Name.ShouldBe("general");
        errors.GetProperty("general").EnumerateArray().ShouldHaveSingleItem();
    }

    private HttpClient CreateClient(string scope)
    {
        HttpClient client = _factory.CreateClient();

        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", _baseFactory.CreateToken(scope));

        return client;
    }

    private sealed class InMemoryCustomerRepository(IEnumerable<int> ids) : ICustomerRepository
    {
        private readonly HashSet<int> _ids = [.. ids];

        private readonly List<int> _deleteCalls = [];

        private readonly List<int> _getCalls = [];

        public IReadOnlyCollection<int> Ids => _ids;

        public IReadOnlyList<int> DeleteCalls => _deleteCalls;

        public IReadOnlyList<int> GetCalls => _getCalls;

        public Task<bool> DeleteByIdAsync(int id, CancellationToken cancellationToken)
        {
            _deleteCalls.Add(id);

            return Task.FromResult(_ids.Remove(id));
        }

        public Task<Customer?> GetByIdAsync(int id, CancellationToken cancellationToken)
        {
            _getCalls.Add(id);

            Customer? customer = _ids.Contains(id)
                ? Customer.Create("Ana Teste", Email.Create("ana@example.com").Value!,
                    "Test City", "TS", new DateOnly(2026, 1, 10), Gender.Female,
                    DateTimeOffset.UnixEpoch).Value
                : null;

            return Task.FromResult(customer);
        }

        public Task<JacksonPage> GetPagedAsync(
            CustomerPagedFilter filter, CancellationToken cancellationToken)
        {
            throw new NotSupportedException();
        }
    }
}
