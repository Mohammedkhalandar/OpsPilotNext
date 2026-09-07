using OpsPilotNext.Application.Interfaces.Employees;

namespace OpsPilotNext.Application.Employees.Commands;

public sealed class ToggleEmployeeStatusCommandHandler
{
    private readonly IEmployeeRepository _employeeRepository;

    public ToggleEmployeeStatusCommandHandler(
        IEmployeeRepository employeeRepository)
    {
        _employeeRepository = employeeRepository;
    }

    public async Task Handle(
        ToggleEmployeeStatusCommand command,
        CancellationToken cancellationToken = default)
    {
        var employee = await _employeeRepository.GetByIdAsync(
            command.Id,
            cancellationToken);

        if (employee is null)
        {
            throw new KeyNotFoundException("Employee not found");
        }

        employee.ToggleStatus();

        await _employeeRepository.UpdateAsync(
            employee,
            cancellationToken);
    }
}