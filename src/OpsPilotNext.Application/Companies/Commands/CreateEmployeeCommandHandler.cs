using OpsPilotNext.Application.Interfaces;
using OpsPilotNext.Application.Interfaces.Employees;
using OpsPilotNext.Domain.Employees;

namespace OpsPilotNext.Application.Employees.Commands;

public sealed class CreateEmployeeCommandHandler
{
    private readonly IEmployeeRepository _employeeRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateEmployeeCommandHandler(
        IEmployeeRepository employeeRepository,
        IUnitOfWork unitOfWork)
    {
        _employeeRepository = employeeRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> Handle(
        CreateEmployeeCommand command,
        CancellationToken cancellationToken = default)
    {
        var employee = new Employee(
            command.CompanyId,
            command.FirstName,
            command.LastName,
            command.Email,
            command.Phone,
            command.JobTitle,
            command.CreatedBy);

        await _employeeRepository.AddAsync(
            employee,
            cancellationToken);

        await _unitOfWork.SaveChangesAsync(
            cancellationToken);

        return employee.Id;
    }
}