using OpsPilotNext.Application.Interfaces.Employees;

namespace OpsPilotNext.Application.Employees.Commands;

public sealed class UpdateEmployeeCommandHandler
{
    private readonly IEmployeeRepository _employeeRepository;

    public UpdateEmployeeCommandHandler(
        IEmployeeRepository employeeRepository)
    {
        _employeeRepository = employeeRepository;
    }

    public async Task<bool> Handle(
        UpdateEmployeeCommand command,
        CancellationToken cancellationToken = default)
    {
        var employee = await _employeeRepository.GetByIdAsync(
            command.Id,
            cancellationToken);

        if (employee is null)
        {
            return false;
        }

        employee.Update(
            command.FirstName,
            command.LastName,
            command.Email,
            command.Phone,
            command.JobTitle,
            command.UpdatedBy);

        await _employeeRepository.UpdateAsync(
            employee,
            cancellationToken);

        return true;
    }
}