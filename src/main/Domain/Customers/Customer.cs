using JacksonVeroneze.NET.Result;
using NttBankApi.Domain.Enums;
using NttBankApi.Domain.ValueObjects;

namespace NttBankApi.Domain.Customers;

public sealed class Customer
{
    private const int NameMaxLength = 100;

    private static readonly Error NameInvalid =
        Error.Create("Customer.NameInvalid",
            "Name is required and must have at most 100 characters.");

    public int Id { get; }

    public string? Name { get; }

    public Gender? Gender { get; }

    public DateOnly? DateOfBirth { get; }

    public string? City { get; }

    public string? State { get; }

    public string? Phone { get; }

    public Email? Email { get; }

    public string? Occupation { get; }

    public decimal? AnnualIncome { get; }

    public DateOnly? JoinDate { get; }

    public int? CreditScore { get; }

    private Customer(
        string? name, Gender? gender, DateOnly? dateOfBirth,
        string? city, string? state, string? phone, Email? email,
        string? occupation, decimal? annualIncome,
        DateOnly? joinDate, int? creditScore)
    {
        Name = name;
        Gender = gender;
        DateOfBirth = dateOfBirth;
        City = city;
        State = state;
        Phone = phone;
        Email = email;
        Occupation = occupation;
        AnnualIncome = annualIncome;
        JoinDate = joinDate;
        CreditScore = creditScore;
    }

    public static Result<Customer> Create(
        string name, Gender? gender, DateOnly? dateOfBirth,
        string? city, string? state, string? phone, Email? email,
        string? occupation, decimal? annualIncome,
        DateOnly? joinDate, int? creditScore)
    {
        var sanitizedName = name.Trim();

        if (sanitizedName.Length is 0 or > NameMaxLength)
        {
            return Result<Customer>.FromInvalid(NameInvalid);
        }

        return Result<Customer>.WithSuccess(
            new Customer(sanitizedName, gender, dateOfBirth,
                city, state, phone, email,
                occupation, annualIncome,
                joinDate, creditScore));
    }
}
