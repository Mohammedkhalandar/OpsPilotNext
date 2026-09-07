using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

using OpsPilotNext.Application.Interfaces;
using OpsPilotNext.Application.Interfaces.Authentication;
using OpsPilotNext.Application.Interfaces.Companies;
using OpsPilotNext.Application.Interfaces.Employees;

using OpsPilotNext.Application.Companies.Commands;
using OpsPilotNext.Application.Companies.Queries;

using OpsPilotNext.Application.Employees.Commands;
using OpsPilotNext.Application.Employees.Queries;

using OpsPilotNext.Infrastructure.Authentication;
using OpsPilotNext.Infrastructure.Companies;
using OpsPilotNext.Infrastructure.Companies.Repositories;
using OpsPilotNext.Infrastructure.Employees;
using OpsPilotNext.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

// ==================================================
// CONTROLLERS
// ==================================================

builder.Services.AddControllers();

// ==================================================
// DATABASE
// ==================================================

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

// ==================================================
// UNIT OF WORK
// ==================================================

builder.Services.AddScoped<IUnitOfWork>(provider =>
    provider.GetRequiredService<ApplicationDbContext>());

// ==================================================
// REPOSITORIES
// ==================================================

builder.Services.AddScoped<ICompanyRepository, CompanyRepository>();
builder.Services.AddScoped<IEmployeeRepository, EmployeeRepository>();

// ==================================================
// COMPANY HANDLERS
// ==================================================

builder.Services.AddScoped<CreateCompanyCommandHandler>();
builder.Services.AddScoped<GetCompaniesQueryHandler>();
builder.Services.AddScoped<GetCompanyByIdQueryHandler>();
builder.Services.AddScoped<UpdateCompanyCommandHandler>();
builder.Services.AddScoped<DeleteCompanyCommandHandler>();
builder.Services.AddScoped<ToggleCompanyStatusCommandHandler>();

// ==================================================
// EMPLOYEE HANDLERS
// ==================================================

builder.Services.AddScoped<CreateEmployeeCommandHandler>();
builder.Services.AddScoped<GetEmployeesQueryHandler>();
builder.Services.AddScoped<GetEmployeeByIdQueryHandler>();
builder.Services.AddScoped<UpdateEmployeeCommandHandler>();
builder.Services.AddScoped<DeleteEmployeeCommandHandler>();
builder.Services.AddScoped<ToggleEmployeeStatusCommandHandler>();

// ==================================================
// AUTHENTICATION SERVICES
// ==================================================

builder.Services.AddScoped<IJwtTokenService, JwtTokenService>();
builder.Services.AddScoped<IPasswordService, PasswordService>();

// ==================================================
// JWT AUTHENTICATION
// ==================================================

builder.Services
    .AddAuthentication("Bearer")
    .AddJwtBearer("Bearer", options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,

            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],

            IssuerSigningKey = new SymmetricSecurityKey(
                System.Text.Encoding.UTF8.GetBytes(
                    builder.Configuration["Jwt:Key"]!))
        };
    });

// ==================================================
// AUTHORIZATION
// ==================================================

builder.Services.AddAuthorization();

// ==================================================
// SWAGGER
// ==================================================

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new Microsoft.OpenApi.OpenApiInfo
    {
        Title = "OpsPilotNext.Api",
        Version = "v1"
    });

    // --------------------------------------------------
    // JWT Bearer Security Definition
    // --------------------------------------------------

    options.AddSecurityDefinition(
        "Bearer",
        new Microsoft.OpenApi.OpenApiSecurityScheme
        {
            Type = Microsoft.OpenApi.SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT",
            Name = "Authorization",
            In = Microsoft.OpenApi.ParameterLocation.Header,
            Description = "Enter your JWT token."
        });

    // --------------------------------------------------
    // JWT Security Requirement
    // --------------------------------------------------

    options.AddSecurityRequirement(document =>
        new Microsoft.OpenApi.OpenApiSecurityRequirement
        {
            [
                new Microsoft.OpenApi.OpenApiSecuritySchemeReference(
                    "Bearer",
                    document)
            ] = new List<string>()
        });
});

// ==================================================
// BUILD APPLICATION
// ==================================================

var app = builder.Build();

// ==================================================
// SWAGGER MIDDLEWARE
// ==================================================

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// ==================================================
// HTTPS
// ==================================================

app.UseHttpsRedirection();

// ==================================================
// AUTHENTICATION
// IMPORTANT: Authentication MUST come before Authorization
// ==================================================

app.UseAuthentication();

// ==================================================
// AUTHORIZATION
// ==================================================

app.UseAuthorization();

// ==================================================
// CONTROLLERS
// ==================================================

app.MapControllers();

// ==================================================
// RUN
// ==================================================

app.Run();