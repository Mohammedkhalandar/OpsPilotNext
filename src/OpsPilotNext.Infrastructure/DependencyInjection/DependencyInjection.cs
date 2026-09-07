using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using OpsPilotNext.Application.Interfaces;
using OpsPilotNext.Application.Interfaces.Companies;
using OpsPilotNext.Application.Interfaces.Employees;
using OpsPilotNext.Infrastructure.Companies.Repositories;
using OpsPilotNext.Infrastructure.Employees;
using OpsPilotNext.Infrastructure.Persistence;

namespace OpsPilotNext.Infrastructure.DependencyInjection;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        string connectionString)
    {
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(connectionString));

        services.AddScoped<IUnitOfWork>(provider =>
            provider.GetRequiredService<ApplicationDbContext>());

        services.AddScoped<ICompanyRepository, CompanyRepository>();

        services.AddScoped<IEmployeeRepository, EmployeeRepository>();

        return services;
    }
}