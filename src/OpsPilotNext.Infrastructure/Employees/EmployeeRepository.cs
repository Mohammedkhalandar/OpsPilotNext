using Microsoft.EntityFrameworkCore;
using OpsPilotNext.Application.Interfaces.Employees;
using OpsPilotNext.Domain.Employees;
using OpsPilotNext.Infrastructure.Persistence;

namespace OpsPilotNext.Infrastructure.Employees;

public sealed class EmployeeRepository : IEmployeeRepository
{
    private readonly ApplicationDbContext _context;

    public EmployeeRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Employee> AddAsync(
        Employee employee,
        CancellationToken cancellationToken = default)
    {
        await _context.Employees.AddAsync(
            employee,
            cancellationToken);

        return employee;
    }

    public async Task<IReadOnlyList<Employee>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        return await _context.Employees
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public async Task<Employee?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return await _context.Employees
            .FirstOrDefaultAsync(
                employee => employee.Id == id,
                cancellationToken);
    }

    public async Task UpdateAsync(
        Employee employee,
        CancellationToken cancellationToken = default)
    {
        _context.Employees.Update(employee);

        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(
        Employee employee,
        CancellationToken cancellationToken = default)
    {
        _context.Employees.Remove(employee);

        await _context.SaveChangesAsync(cancellationToken);
    }
}