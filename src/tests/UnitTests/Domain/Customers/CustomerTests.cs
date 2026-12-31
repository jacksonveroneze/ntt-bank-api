using NttBankApi.Domain.Customers;
using NttBankApi.Domain.Enums;
using NttBankApi.Domain.ValueObjects;
using Shouldly;
using Xunit;

namespace NttBankApi.UnitTests.Domain.Customers;

public sealed class CustomerTests
{
    // CA-16
    [Fact]
    public void Initializer_Ca16AllData_KeepsGivenData()
    {
        // Arrange
        Email email = Email.Create("synthetic@example.test").Value!;
        DateOnly dateOfBirth = new(1990, 5, 20);
        DateOnly joinDate = new(2020, 1, 10);

        // Act
        Customer customer = new Customer
        {
            Name = "Ana Teste",
            Gender = Gender.Female,
            DateOfBirth = dateOfBirth,
            City = "Test City",
            State = "TS",
            Phone = "000000000",
            Email = email,
            Occupation = "Tester",
            AnnualIncome = 1234.56m,
            JoinDate = joinDate,
            CreditScore = 700,
        };

        // Assert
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
}
