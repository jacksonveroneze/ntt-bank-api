using JacksonVeroneze.NET.Result;

namespace NttBankApi.Domain.ValueObjects;

public sealed record Email
{
    private const int MaxLength = 100;

    private static readonly Error Invalid =
        Error.Create("Email.Invalid",
            "Email is required and must have at most 100 characters.");

    public string Value { get; }

    private Email(string value)
    {
        Value = value;
    }

    public static Result<Email> Create(string value)
    {
        string sanitized = value.Trim().ToLowerInvariant();

        if (sanitized.Length == 0)
        {
            return Result<Email>.FromInvalid(Invalid);
        }

        if (sanitized.Length > MaxLength)
        {
            return Result<Email>.FromInvalid(Invalid);
        }

        return Result<Email>.WithSuccess(
            new Email(sanitized));
    }

    public override string ToString()
    {
        return "***";
    }
}
