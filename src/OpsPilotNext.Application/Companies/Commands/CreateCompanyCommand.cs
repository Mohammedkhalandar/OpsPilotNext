namespace OpsPilotNext.Application.Companies.Commands;

public sealed record CreateCompanyCommand(
    string Name,
    string? Description,
    string? Email,
    string? CreatedBy
);