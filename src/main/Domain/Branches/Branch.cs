using JacksonVeroneze.NET.Result;

namespace NttBankApi.Domain.Branches;

public sealed class Branch
{
    public int Id { get; }

    public string? BranchName { get; }

    public string? City { get; }

    public string? State { get; }

    public DateOnly? OpenedDate { get; }

    public string? IfscCode { get; }

    private Branch(
        string? branchName, string? city, string? state,
        DateOnly? openedDate, string? ifscCode)
    {
        BranchName = branchName;
        City = city;
        State = state;
        OpenedDate = openedDate;
        IfscCode = ifscCode;
    }

    public static Result<Branch> Create(
        string? branchName, string? city, string? state,
        DateOnly? openedDate, string? ifscCode)
    {
        return Result<Branch>.WithSuccess(
            new Branch(branchName, city, state, openedDate, ifscCode));
    }
}
