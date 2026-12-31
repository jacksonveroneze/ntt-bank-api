namespace NttBankApi.Application.Features.Branches.Common.Models;

public sealed record BranchResponse(
    int Id,
    string? BranchName,
    string? City,
    string? State,
    DateOnly? OpenedDate,
    string? IfscCode);
