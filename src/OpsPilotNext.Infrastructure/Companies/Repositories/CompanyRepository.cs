using Microsoft.EntityFrameworkCore;
using OpsPilotNext.Application.Interfaces.Companies;
using OpsPilotNext.Domain.Companies;
using OpsPilotNext.Infrastructure.Persistence;

namespace OpsPilotNext.Infrastructure.Companies.Repositories;

public sealed class CompanyRepository : ICompanyRepository
{
    private readonly ApplicationDbContext _context;

    public CompanyRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Company?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return await _context.Companies
            .FirstOrDefaultAsync(
                company => company.Id == id,
                cancellationToken);
    }

    public async Task<IReadOnlyList<Company>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        return await _context.Companies
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(
        Company company,
        CancellationToken cancellationToken = default)
    {
        await _context.Companies.AddAsync(
            company,
            cancellationToken);
    }

    public void Update(Company company)
    {
        _context.Companies.Update(company);
    }

    public void Remove(Company company)
    {
        _context.Companies.Remove(company);
    }
}