using OpsPilotNext.Domain.Employees;

namespace OpsPilotNext.Application.Interfaces.Employees;

public interface IEmployeeRepository
{
    Task<Employee> AddAsync(
        Employee employee,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Employee>> GetAllAsync(
        CancellationToken cancellationToken = default);

    Task<Employee?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task UpdateAsync(
        Employee employee,
        CancellationToken cancellationToken = default);

    Task DeleteAsync(
        Employee employee,
        CancellationToken cancellationToken = default);
}