namespace NttBankApi.Domain.Branches;

public sealed class Branch
{
    public int Id { get; init; }

    public string? BranchName { get; init; }

    public string? City { get; init; }

    public string? State { get; init; }

    public DateOnly? OpenedDate { get; init; }

    public string? IfscCode { get; init; }
}
