namespace OpsPilotNext.Application.Companies.Commands;

public sealed record UpdateCompanyCommand(
    Guid Id,
    string Name,
    string? Description,
    string? Email,
    bool IsActive,
    string? UpdatedBy
);