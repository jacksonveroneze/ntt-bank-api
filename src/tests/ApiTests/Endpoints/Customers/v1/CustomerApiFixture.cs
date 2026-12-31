using System.Linq.Expressions;
using System.Net.Http.Headers;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text.Json;
using JacksonVeroneze.NET.EntityFramework.Interfaces;
using JacksonVeroneze.NET.Pagination.Offset;
using JacksonVeroneze.NET.Pagination.Offset.Extensions;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using NttBankApi.ApiTests.Support;
using NttBankApi.Domain.Customers;
using NttBankApi.Domain.Enums;
using NttBankApi.Domain.ValueObjects;
using NttBankApi.Infrastructure.Context;
using Shouldly;

namespace NttBankApi.ApiTests.Endpoints.Customers.v1;

// o repositório real é executado; só o IEfCoreRepository é trocado por uma lista em memória
internal sealed class CustomerApiFixture : IDisposable
{
    public static readonly string[] AllFields =
    [
        "id", "name", "gender", "dateOfBirth", "city", "state", "phone",
        "email", "occupation", "annualIncome", "joinDate", "creditScore",
    ];

    private readonly ApiWebApplicationFactory _baseFactory = new();

    private readonly WebApplicationFactory<Program> _factory;

    public CustomerApiFixture()
    {
        SetupStore();

        _factory = _baseFactory.WithWebHostBuilder(builder =>
        {
            // nenhum teste pode alcançar um banco real
            builder.UseSetting("Database:ConnectionString", "Host=database.invalid");

            builder.ConfigureTestServices(services =>
            {
                services.AddSingleton(Store.Object);
            });
        });
    }

    public List<Customer> Customers { get; } = [];

    public Mock<IEfCoreRepository<Customer, DefaultDbContext>> Store { get; } =
        new(MockBehavior.Strict);

    public static Customer FullCustomer(int id, Gender gender)
    {
        Customer customer = Customer.Create("Cliente Teste", gender,
            new DateOnly(1990, 5, 20), "Test City", "TS", "000000000",
            Email.Create("synthetic@example.test").Value, "Tester", 1234.56m,
            new DateOnly(2020, 1, 10), 700).Value.ShouldNotBeNull();

        return WithId(customer, id);
    }

    // simula a linha do banco que só tem a chave: o EF não passa por Create
    public static Customer EmptyCustomer(int id)
    {
        Customer customer = (Customer)RuntimeHelpers
            .GetUninitializedObject(typeof(Customer));

        return WithId(customer, id);
    }

    public Task<HttpResponseMessage> GetAsync(string path)
    {
        return SendAsync(HttpMethod.Get, path, "customers.read");
    }

    public async Task<HttpResponseMessage> SendAsync(
        HttpMethod method, string path, string scope)
    {
        using HttpClient client = _factory.CreateClient();
        using HttpRequestMessage request = new(method, new Uri(path, UriKind.Relative));

        request.Headers.Authorization = new AuthenticationHeaderValue(
            "Bearer", _baseFactory.CreateToken(scope));

        return await client.SendAsync(request);
    }

    public static async Task<JsonDocument> ReadJsonAsync(HttpResponseMessage response)
    {
        return JsonDocument.Parse(await response.Content.ReadAsStringAsync());
    }

    public static List<string> FieldNames(JsonElement element)
    {
        return element.EnumerateObject()
            .Select(property => property.Name)
            .ToList();
    }

    public void Dispose()
    {
        _factory.Dispose();
        _baseFactory.Dispose();
    }

    private static Customer WithId(Customer customer, int id)
    {
        FieldInfo field = typeof(Customer)
            .GetField("<Id>k__BackingField",
                BindingFlags.Instance | BindingFlags.NonPublic)
            .ShouldNotBeNull();

        field.SetValue(customer, id);

        return customer;
    }

    private void SetupStore()
    {
        Store
            .Setup(store => store.GetByIdAsync(
                It.IsAny<Expression<Func<Customer, bool>>>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((Expression<Func<Customer, bool>> expression, CancellationToken _) =>
                Customers.SingleOrDefault(expression.Compile()));

        Store
            .Setup(store => store.GetPagedAsync(
                It.IsAny<PaginationParameters>(),
                It.IsAny<Expression<Func<Customer, bool>>>(),
                It.IsAny<Expression<Func<Customer, int>>>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((
                PaginationParameters pagination,
                Expression<Func<Customer, bool>> expression,
                Expression<Func<Customer, int>> order,
                CancellationToken _) =>
            {
                Customer[] matches = Customers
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
}
