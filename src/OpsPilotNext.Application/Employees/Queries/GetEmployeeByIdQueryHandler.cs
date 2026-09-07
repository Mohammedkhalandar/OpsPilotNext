using OpsPilotNext.Application.Interfaces.Employees;
using OpsPilotNext.Domain.Employees;

namespace OpsPilotNext.Application.Employees.Queries;

public sealed class GetEmployeeByIdQueryHandler
{
    private readonly IEmployeeRepository _employeeRepository;

    public GetEmployeeByIdQueryHandler(
        IEmployeeRepository employeeRepository)
    {
        _employeeRepository = employeeRepository;
    }

    public async Task<Employee?> Handle(
        GetEmployeeByIdQuery query,
        CancellationToken cancellationToken = default)
    {
        return await _employeeRepository.GetByIdAsync(
            query.Id,
            cancellationToken);
    }
}