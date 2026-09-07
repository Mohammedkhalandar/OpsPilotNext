using OpsPilotNext.Application.Interfaces.Employees;
using OpsPilotNext.Domain.Employees;

namespace OpsPilotNext.Application.Employees.Queries;

public sealed class GetEmployeesQueryHandler
{
    private readonly IEmployeeRepository _employeeRepository;

    public GetEmployeesQueryHandler(
        IEmployeeRepository employeeRepository)
    {
        _employeeRepository = employeeRepository;
    }

    public async Task<IReadOnlyList<Employee>> Handle(
        GetEmployeesQuery query,
        CancellationToken cancellationToken = default)
    {
        return await _employeeRepository.GetAllAsync(
            cancellationToken);
    }
}