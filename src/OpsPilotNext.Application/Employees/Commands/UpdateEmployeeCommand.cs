namespace OpsPilotNext.Application.Employees.Commands;

public sealed record UpdateEmployeeCommand(
    Guid Id,
    Guid CompanyId,
    string FirstName,
    string LastName,
    string Email,
    string? Phone,
    string? JobTitle,
    bool IsActive,
    string UpdatedBy);