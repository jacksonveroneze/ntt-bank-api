using JacksonVeroneze.NET.Result;
using NttBankApi.Domain.ValueObjects;
using Shouldly;
using Xunit;

namespace NttBankApi.UnitTests.Domain.ValueObjects;

public sealed class EmailTests
{
    // CA-12
    [Fact]
    public void Create_Ca12SpacesAndUpperCase_ReturnsSanitizedEmail()
    {
        // Arrange
        const string value = "  Ana@Example.com ";

        // Act
        Result<Email> result = Email.Create(value);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        result.Value!.Value.ShouldBe("ana@example.com");
    }

    // CA-13
    [Fact]
    public void Create_Ca13BlankValue_ReturnsEmailInvalid()
    {
        // Arrange
        const string value = "   ";

        // Act
        Result<Email> result = Email.Create(value);

        // Assert
        result.Type.ShouldBe(ResultType.Invalid);
        result.FirstError!.Code.ShouldBe("Email.Invalid");
    }

    // CA-14
    [Fact]
    public void Create_Ca14ValueAboveMaxLength_ReturnsEmailInvalid()
    {
        // Arrange
        string value = new('a', 101);

        // Act
        Result<Email> result = Email.Create(value);

        // Assert
        result.Type.ShouldBe(ResultType.Invalid);
        result.FirstError!.Code.ShouldBe("Email.Invalid");
    }

    // CA-15
    [Fact]
    public void Create_Ca15ValueAtMaxLength_ReturnsSuccess()
    {
        // Arrange
        string value = new('a', 100);

        // Act
        Result<Email> result = Email.Create(value);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        result.Value!.Value.ShouldBe(value);
    }
}
