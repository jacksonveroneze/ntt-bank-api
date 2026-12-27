using JacksonVeroneze.NET.Result;
using NttBankApi.Domain.Enums;
using NttBankApi.Domain.ValueObjects;

namespace NttBankApi.Domain.Customers;

public sealed class Customer
{
    private const int NameMaxLength = 256;

    private static readonly Error NameInvalid =
        Error.Create("Customer.NameInvalid",
            "Name is required and must have at most 256 characters.");

    public string Id { get; } = string.Empty;

    public string Name { get; }

    public Email Email { get; }

    public string City { get; }

    public string State { get; }

    public DateOnly JoinDate { get; }

    public DateTimeOffset CreatedAt { get; }

    public Gender Gender { get; }

    public CustomerStatus Status { get; }

    private Customer(
        string name, Email email,
        string city, string state, DateOnly joinDate,
        DateTimeOffset createdAt, Gender gender, CustomerStatus status)
    {
        Name = name;
        Email = email;
        City = city;
        State = state;
        JoinDate = joinDate;
        CreatedAt = createdAt;
        Gender = gender;
        Status = status;
    }

    public static Result<Customer> Create(
        string name, Email email,
        string city, string state, DateOnly joinDate,
        Gender gender, DateTimeOffset createdAt)
    {
        var sanitizedName = name.Trim();

        if (sanitizedName.Length is 0 or > NameMaxLength)
        {
            return Result<Customer>.FromInvalid(NameInvalid);
        }

        return Result<Customer>.WithSuccess(
            new Customer(sanitizedName, email,
                city, state, joinDate,
                createdAt, gender, CustomerStatus.Inactive));
    }
}
