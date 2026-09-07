namespace OpsPilotNext.Application.Employees.Commands;

public sealed record CreateEmployeeCommand(
    Guid CompanyId,
    string FirstName,
    string LastName,
    string Email,
    string? Phone,
    string? JobTitle,
    string? CreatedBy);