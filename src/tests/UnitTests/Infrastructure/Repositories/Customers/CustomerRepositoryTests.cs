using System.Globalization;
using System.Reflection;
using JacksonVeroneze.NET.Pagination.Offset;
using NttBankApi.Application.Features.Customers.Common.Filters;
using NttBankApi.Domain.Customers;
using NttBankApi.Domain.Enums;
using NttBankApi.Domain.ValueObjects;
using NttBankApi.Infrastructure.Repositories.Customers;
using Shouldly;
using Xunit;
using SortDirection = JacksonVeroneze.NET.Pagination.Enums.SortDirection;

namespace NttBankApi.UnitTests.Infrastructure.Repositories.Customers;

public sealed class CustomerRepositoryTests
{
    private static readonly Customer[] Customers =
    [
        CreateCustomer(3, "Carla Teste", Gender.Female, CustomerStatus.Active, 3),
        CreateCustomer(1, "Bruno Teste", Gender.Male, CustomerStatus.Inactive, 4),
        CreateCustomer(5, "Ana Teste", Gender.Female, CustomerStatus.Inactive, 1),
        CreateCustomer(2, "Davi Teste", Gender.Male, CustomerStatus.Active, 5),
        CreateCustomer(4, "Eva Teste", Gender.Other, CustomerStatus.Active, 2),
    ];

    private static readonly Customer[] TiedCustomers =
    [
        CreateCustomer(3, "Ana Teste", Gender.Female, CustomerStatus.Active, 1),
        CreateCustomer(4, "Bia Teste", Gender.Female, CustomerStatus.Active, 2),
        CreateCustomer(1, "Ana Teste", Gender.Female, CustomerStatus.Active, 1),
        CreateCustomer(2, "Ana Teste", Gender.Female, CustomerStatus.Active, 1),
    ];

    // CA-20
    [Fact]
    public void ApplyOrderAndPage_Ca20SecondPage_ReturnsThirdAndFourthCustomers()
    {
        // Arrange
        PaginationParameters pagination = new(2, 2, "Id", SortDirection.Ascending);

        // Act
        IQueryable<Customer> result = CustomerRepository
            .ApplyOrderAndPage(Customers.AsQueryable(), pagination);

        // Assert
        result.Select(customer => customer.Id).ShouldBe([3, 4]);
    }

    // CA-20
    [Theory]
    [InlineData(4, 2)]
    [InlineData(int.MaxValue, 100)]
    public void ApplyOrderAndPage_Ca20PageBeyondTotal_ReturnsEmpty(int page, int pageSize)
    {
        // Arrange
        PaginationParameters pagination = new(page, pageSize, "Id", SortDirection.Ascending);

        // Act
        IQueryable<Customer> result = CustomerRepository
            .ApplyOrderAndPage(Customers.AsQueryable(), pagination);

        // Assert
        result.ShouldBeEmpty();
    }

    // CA-25
    [Fact]
    public void ApplyFilter_Ca25NoFilter_ReturnsAllCustomers()
    {
        // Arrange
        CustomerPagedFilter filter = new();

        // Act
        IQueryable<Customer> result = CustomerRepository
            .ApplyFilter(Customers.AsQueryable(), filter);

        // Assert
        result.Select(customer => customer.Id).ShouldBe([1, 2, 3, 4, 5], ignoreOrder: true);
    }

    // CA-26
    [Fact]
    public void ApplyFilter_Ca26Gender_ReturnsOnlyThatGender()
    {
        // Arrange
        CustomerPagedFilter filter = new() { Gender = Gender.Female };

        // Act
        IQueryable<Customer> result = CustomerRepository
            .ApplyFilter(Customers.AsQueryable(), filter);

        // Assert
        result.Select(customer => customer.Id).ShouldBe([3, 5], ignoreOrder: true);
    }

    // CA-27
    [Fact]
    public void ApplyFilter_Ca27Status_ReturnsOnlyThatStatus()
    {
        // Arrange
        CustomerPagedFilter filter = new() { Status = CustomerStatus.Active };

        // Act
        IQueryable<Customer> result = CustomerRepository
            .ApplyFilter(Customers.AsQueryable(), filter);

        // Assert
        result.Select(customer => customer.Id).ShouldBe([2, 3, 4], ignoreOrder: true);
    }

    // CA-28
    [Fact]
    public void ApplyFilter_Ca28GenderAndStatus_ReturnsOnlyMatchingBoth()
    {
        // Arrange
        CustomerPagedFilter filter = new()
        {
            Gender = Gender.Female,
            Status = CustomerStatus.Active,
        };

        // Act
        IQueryable<Customer> result = CustomerRepository
            .ApplyFilter(Customers.AsQueryable(), filter);

        // Assert
        result.Select(customer => customer.Id).ShouldBe([3]);
    }

    // CA-30
    [Theory]
    [InlineData(SortDirection.Ascending, new[] { 1, 2, 3, 4, 5 })]
    [InlineData(SortDirection.Descending, new[] { 5, 4, 3, 2, 1 })]
    public void ApplyOrderAndPage_Ca30OrderById_ReturnsIdOrder(
        SortDirection direction, int[] expected)
    {
        // Arrange
        PaginationParameters pagination = new(1, 20, "Id", direction);

        // Act
        IQueryable<Customer> result = CustomerRepository
            .ApplyOrderAndPage(Customers.AsQueryable(), pagination);

        // Assert
        result.Select(customer => customer.Id).ShouldBe(expected);
    }

    // CA-31
    [Theory]
    [InlineData(SortDirection.Ascending, new[] { 5, 1, 3, 2, 4 })]
    [InlineData(SortDirection.Descending, new[] { 4, 2, 3, 1, 5 })]
    public void ApplyOrderAndPage_Ca31OrderByName_ReturnsNameOrder(
        SortDirection direction, int[] expected)
    {
        // Arrange
        PaginationParameters pagination = new(1, 20, "Name", direction);

        // Act
        IQueryable<Customer> result = CustomerRepository
            .ApplyOrderAndPage(Customers.AsQueryable(), pagination);

        // Assert
        result.Select(customer => customer.Id).ShouldBe(expected);
    }

    // CA-32
    [Theory]
    [InlineData(SortDirection.Ascending, new[] { 5, 4, 3, 1, 2 })]
    [InlineData(SortDirection.Descending, new[] { 2, 1, 3, 4, 5 })]
    public void ApplyOrderAndPage_Ca32OrderByCreatedAt_ReturnsCreationOrder(
        SortDirection direction, int[] expected)
    {
        // Arrange
        PaginationParameters pagination = new(1, 20, "CreatedAt", direction);

        // Act
        IQueryable<Customer> result = CustomerRepository
            .ApplyOrderAndPage(Customers.AsQueryable(), pagination);

        // Assert
        result.Select(customer => customer.Id).ShouldBe(expected);
    }

    // CA-33
    [Theory]
    [InlineData("Name", SortDirection.Ascending, new[] { 1, 2, 3, 4 })]
    [InlineData("Name", SortDirection.Descending, new[] { 4, 1, 2, 3 })]
    [InlineData("CreatedAt", SortDirection.Ascending, new[] { 1, 2, 3, 4 })]
    [InlineData("CreatedAt", SortDirection.Descending, new[] { 4, 1, 2, 3 })]
    public void ApplyOrderAndPage_Ca33TiedValues_ReturnsTiesByAscendingId(
        string orderBy, SortDirection direction, int[] expected)
    {
        // Arrange
        PaginationParameters pagination = new(1, 20, orderBy, direction);

        // Act
        IQueryable<Customer> result = CustomerRepository
            .ApplyOrderAndPage(TiedCustomers.AsQueryable(), pagination);

        // Assert
        result.Select(customer => customer.Id).ShouldBe(expected);
    }

    // CA-34
    [Theory]
    [InlineData("NAME", new[] { 5, 1, 3, 2, 4 })]
    [InlineData("createdat", new[] { 5, 4, 3, 1, 2 })]
    public void ApplyOrderAndPage_Ca34OrderByInOtherCase_UsesMatchingField(
        string orderBy, int[] expected)
    {
        // Arrange
        PaginationParameters pagination = new(1, 20, orderBy, SortDirection.Ascending);

        // Act
        IQueryable<Customer> result = CustomerRepository
            .ApplyOrderAndPage(Customers.AsQueryable(), pagination);

        // Assert
        result.Select(customer => customer.Id).ShouldBe(expected);
    }

    private static Customer CreateCustomer(int id, string name,
        Gender gender, CustomerStatus status, int createdDay)
    {
        DateTimeOffset createdAt = new(2026, 1, createdDay, 10, 30, 0, TimeSpan.Zero);

        Customer customer = Customer.Create(name,
            Email.Create(string.Create(CultureInfo.InvariantCulture,
                $"customer{id}@example.com")).Value!,
            "Test City", "TS", new DateOnly(2026, 1, 10), gender, createdAt).Value!;

        // Id e Status não são atribuíveis pela entidade (design, decisão 5)
        SetBackingField(customer, nameof(Customer.Id), id);
        SetBackingField(customer, nameof(Customer.Status), status);

        return customer;
    }

    private static void SetBackingField(Customer customer, string property, object value)
    {
        FieldInfo field = typeof(Customer).GetField(
            $"<{property}>k__BackingField",
            BindingFlags.Instance | BindingFlags.NonPublic)!;

        field.SetValue(customer, value);
    }
}
