using OpsPilotNext.Application.Interfaces.Employees;

namespace OpsPilotNext.Application.Employees.Commands;

public sealed class DeleteEmployeeCommandHandler
{
    private readonly IEmployeeRepository _employeeRepository;

    public DeleteEmployeeCommandHandler(
        IEmployeeRepository employeeRepository)
    {
        _employeeRepository = employeeRepository;
    }

    public async Task Handle(
        DeleteEmployeeCommand command,
        CancellationToken cancellationToken)
    {
        var employee = await _employeeRepository.GetByIdAsync(
            command.Id,
            cancellationToken);

        if (employee is null)
        {
            throw new KeyNotFoundException("Employee not found");
        }

        await _employeeRepository.DeleteAsync(
            employee,
            cancellationToken);
    }
}