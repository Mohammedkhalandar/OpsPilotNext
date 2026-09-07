using Microsoft.EntityFrameworkCore;

using OpsPilotNext.Application.Interfaces;
using OpsPilotNext.Domain.Companies;
using OpsPilotNext.Domain.Employees;
using OpsPilotNext.Domain.Users;

namespace OpsPilotNext.Infrastructure.Persistence;

public sealed class ApplicationDbContext : DbContext, IUnitOfWork
{
    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Company> Companies { get; set; }

    public DbSet<Employee> Employees { get; set; }

    public DbSet<User> Users { get; set; }

    public override async Task<int> SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        return await base.SaveChangesAsync(cancellationToken);
    }
}