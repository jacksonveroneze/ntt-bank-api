using System.Globalization;
using JacksonVeroneze.NET.Result;
using NttBankApi.Domain.Customers;
using NttBankApi.Domain.Enums;
using NttBankApi.Domain.ValueObjects;
using Shouldly;
using Xunit;

namespace NttBankApi.UnitTests.Domain.Customers;

public sealed class CustomerTests
{
    private static readonly Email SyntheticEmail =
        Email.Create("ana@example.com").Value!;

    private static readonly DateOnly JoinDate = new(2026, 1, 10);

    private static readonly DateTimeOffset CreatedAt =
        DateTimeOffset.Parse("2026-01-15T10:30:00+00:00", CultureInfo.InvariantCulture);

    // CA-08
    [Fact]
    public void Create_Ca08NameWithOuterSpaces_ReturnsTrimmedName()
    {
        // Arrange
        const string name = "  Ana Teste  ";

        // Act
        Result<Customer> result = Customer.Create(name, SyntheticEmail,
            "Test City", "TS", JoinDate, Gender.Female, CreatedAt);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        result.Value!.Name.ShouldBe("Ana Teste");
    }

    // CA-09
    [Fact]
    public void Create_Ca09BlankName_ReturnsNameInvalid()
    {
        // Arrange
        const string name = "   ";

        // Act
        Result<Customer> result = Customer.Create(name, SyntheticEmail,
            "Test City", "TS", JoinDate, Gender.Female, CreatedAt);

        // Assert
        result.Type.ShouldBe(ResultType.Invalid);
        result.FirstError!.Code.ShouldBe("Customer.NameInvalid");
    }

    // CA-10
    [Fact]
    public void Create_Ca10NameAboveMaxLength_ReturnsNameInvalid()
    {
        // Arrange
        string name = new('a', 257);

        // Act
        Result<Customer> result = Customer.Create(name, SyntheticEmail,
            "Test City", "TS", JoinDate, Gender.Female, CreatedAt);

        // Assert
        result.Type.ShouldBe(ResultType.Invalid);
        result.FirstError!.Code.ShouldBe("Customer.NameInvalid");
    }

    // CA-11
    [Fact]
    public void Create_Ca11NameAtMaxLength_ReturnsSuccess()
    {
        // Arrange
        string name = new('a', 256);

        // Act
        Result<Customer> result = Customer.Create(name, SyntheticEmail,
            "Test City", "TS", JoinDate, Gender.Female, CreatedAt);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        result.Value!.Name.ShouldBe(name);
    }

    // CA-16
    [Fact]
    public void Create_Ca16AllData_ReturnsInactiveCustomerWithGivenData()
    {
        // Arrange
        const string name = "Ana Teste";

        // Act
        Result<Customer> result = Customer.Create(name, SyntheticEmail,
            "Test City", "TS", JoinDate, Gender.Female, CreatedAt);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        result.Value!.Name.ShouldBe("Ana Teste");
        result.Value.Email.ShouldBe(SyntheticEmail);
        result.Value.City.ShouldBe("Test City");
        result.Value.State.ShouldBe("TS");
        result.Value.JoinDate.ShouldBe(JoinDate);
        result.Value.Gender.ShouldBe(Gender.Female);
        result.Value.CreatedAt.ShouldBe(CreatedAt);
        result.Value.Status.ShouldBe(CustomerStatus.Inactive);
    }
}
