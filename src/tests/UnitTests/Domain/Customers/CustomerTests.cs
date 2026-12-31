using JacksonVeroneze.NET.Result;
using NttBankApi.Domain.Customers;
using NttBankApi.Domain.Enums;
using NttBankApi.Domain.ValueObjects;
using Shouldly;
using Xunit;

namespace NttBankApi.UnitTests.Domain.Customers;

public sealed class CustomerTests
{
    // CA-08
    [Fact]
    public void Create_Ca08NameWithOuterSpaces_ReturnsTrimmedName()
    {
        // Act
        Result<Customer> result = CreateWithName("  Ana Teste  ");

        // Assert
        result.IsSuccess.ShouldBeTrue();
        result.Value!.Name.ShouldBe("Ana Teste");
    }

    // CA-09
    [Fact]
    public void Create_Ca09BlankName_ReturnsNameInvalid()
    {
        // Act
        Result<Customer> result = CreateWithName("   ");

        // Assert
        result.Type.ShouldBe(ResultType.Invalid);
        result.FirstError!.Code.ShouldBe("Customer.NameInvalid");
    }

    // CA-10
    [Fact]
    public void Create_Ca10NameAboveColumnLength_ReturnsNameInvalid()
    {
        // Act
        Result<Customer> result = CreateWithName(new string('a', 101));

        // Assert
        result.Type.ShouldBe(ResultType.Invalid);
        result.FirstError!.Code.ShouldBe("Customer.NameInvalid");
    }

    // CA-11
    [Fact]
    public void Create_Ca11NameAtColumnLength_ReturnsSuccess()
    {
        // Act
        Result<Customer> result = CreateWithName(new string('a', 100));

        // Assert
        result.IsSuccess.ShouldBeTrue();
    }

    // CA-16
    [Fact]
    public void Create_Ca16AllData_ReturnsCustomerWithGivenData()
    {
        // Arrange
        Email email = Email.Create("synthetic@example.test").Value!;
        DateOnly dateOfBirth = new(1990, 5, 20);
        DateOnly joinDate = new(2020, 1, 10);

        // Act
        Result<Customer> result = Customer.Create("Ana Teste", Gender.Female,
            dateOfBirth, "Test City", "TS", "000000000", email, "Tester",
            1234.56m, joinDate, 700);

        // Assert
        Customer customer = result.Value.ShouldNotBeNull();
        customer.Gender.ShouldBe(Gender.Female);
        customer.DateOfBirth.ShouldBe(dateOfBirth);
        customer.City.ShouldBe("Test City");
        customer.State.ShouldBe("TS");
        customer.Phone.ShouldBe("000000000");
        customer.Email.ShouldBe(email);
        customer.Occupation.ShouldBe("Tester");
        customer.AnnualIncome.ShouldBe(1234.56m);
        customer.JoinDate.ShouldBe(joinDate);
        customer.CreditScore.ShouldBe(700);
    }

    private static Result<Customer> CreateWithName(string name)
    {
        return Customer.Create(name,
            null, null, null, null, null, null, null, null, null, null);
    }
}
