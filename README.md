# OpsPilotNext

OpsPilotNext is a backend Web API project built using ASP.NET Core and .NET 10.

The project provides secure authentication and CRUD operations for managing companies and employees. It follows a layered architecture with separation between API, Application, Domain, Infrastructure, and Shared Kernel components.

## 🚀 Features

- User Registration
- User Login
- JWT Authentication
- Password Hashing
- Protected API endpoints
- Company Management
- Employee Management
- Company Active/Inactive Status
- Employee Active/Inactive Status
- Entity Framework Core
- SQL Server / LocalDB
- EF Core Migrations
- Repository Pattern
- Unit of Work Pattern
- Swagger API Documentation
- Clean separation of application layers

## 🛠️ Technologies

- C#
- .NET 10
- ASP.NET Core Web API
- Entity Framework Core
- SQL Server
- JWT Bearer Authentication
- Swagger / OpenAPI
- Git & GitHub

## 🏗️ Architecture

The project is organized into multiple layers:

```text
OpsPilotNext
│
├── src
│   │
│   ├── OpsPilotNext.Api
│   │   ├── Controllers
│   │   ├── Program.cs
│   │   └── appsettings.json
│   │
│   ├── OpsPilotNext.Application
│   │   ├── Authentication
│   │   ├── Companies
│   │   ├── Employees
│   │   └── Interfaces
│   │
│   ├── OpsPilotNext.Domain
│   │   ├── Companies
│   │   ├── Employees
│   │   └── Users
│   │
│   ├── OpsPilotNext.Infrastructure
│   │   ├── Authentication
│   │   ├── Companies
│   │   ├── Employees
│   │   ├── Migrations
│   │   ├── Persistence
│   │   └── UnitOfWork.cs
│   │
│   └── OpsPilotNext.SharedKernel
│       ├── Entity.cs
│       ├── AuditableEntity.cs
│       ├── DomainEvent.cs
│       ├── Result.cs
│       └── ResultT.cs
│
├── .gitignore
├── global.json
└── OpsPilotNext.slnx
🔐 Authentication

The API uses JWT Bearer authentication.

Authentication endpoints:

POST /api/Auth/register
POST /api/Auth/login
GET  /api/Auth/test

After successful login, the API returns a JWT token.

The token can then be used to access protected endpoints through Swagger.

In Swagger:

Authorize
    ↓
Bearer <JWT_TOKEN>
🏢 Company Management

Company endpoints:

POST   /api/Companies
GET    /api/Companies
GET    /api/Companies/{id}
PUT    /api/Companies/{id}
DELETE /api/Companies/{id}
PATCH  /api/Companies/{id}/status

Company information includes:

Name
Description
Email
Active/Inactive status
Created date
Updated date
Created by
Updated by
👨‍💼 Employee Management

Employee endpoints:

POST   /api/Employees
GET    /api/Employees
GET    /api/Employees/{id}
PUT    /api/Employees/{id}
DELETE /api/Employees/{id}
PATCH  /api/Employees/{id}/status

Employees are managed through the Employee API and stored using Entity Framework Core.

🗄️ Database

The project uses:

SQL Server LocalDB

Database:

OpsPilotNextDb

Entity Framework Core migrations are included in:

src/OpsPilotNext.Infrastructure/Migrations
📚 Swagger

Swagger is enabled for API testing and documentation.

When the application is running, open:

http://localhost:5253/swagger

Swagger provides an interactive interface for testing:

Authentication
Companies
Employees
▶️ Running the Project
1. Clone the repository
git clone https://github.com/Mohammedkhalandar/OpsPilotNext.git
2. Open the project
cd OpsPilotNext
3. Restore dependencies
dotnet restore
4. Build the project
dotnet build
5. Run the API
dotnet run --project .\src\OpsPilotNext.Api\OpsPilotNext.Api.csproj
6. Open Swagger
http://localhost:5253/swagger
🔄 Database Migrations

The project contains Entity Framework Core migrations.

To apply pending migrations:

dotnet ef database update --project .\src\OpsPilotNext.Infrastructure\OpsPilotNext.Infrastructure.csproj --startup-project .\src\OpsPilotNext.Api\OpsPilotNext.Api.csproj
🔑 Configuration

Application configuration is stored in:

src/OpsPilotNext.Api/appsettings.json

The project requires configuration for:

SQL Server connection string
JWT signing key
JWT issuer
JWT audience
⚠️ Security

Do not commit real production passwords, database credentials, API keys, or production JWT signing keys to GitHub.

For production environments, secrets should be stored using secure configuration such as environment variables, user secrets, or a secrets-management service.

🧪 API Testing Flow

Recommended testing sequence:

1. Register User
       ↓
2. Login
       ↓
3. Copy JWT Token
       ↓
4. Click Authorize in Swagger
       ↓
5. Enter Bearer Token
       ↓
6. Test Company APIs
       ↓
7. Test Employee APIs
📌 Project Status

Current implementation includes:

✅ Authentication
✅ JWT Authorization
✅ Company CRUD
✅ Employee CRUD
✅ Company Status Management
✅ Employee Status Management
✅ SQL Server Database
✅ Entity Framework Core
✅ Database Migrations
✅ Swagger
✅ Repository Pattern
✅ Unit of Work Pattern
✅ GitHub Repository
🚀 Future Improvements

Possible future enhancements:

Role-based authorization
Global exception handling
FluentValidation
Pagination and filtering
Structured logging
Automated unit tests
Integration tests
Docker support
CI/CD with GitHub Actions
Production database configuration
Refresh tokens
API versioning


👨‍💻 Author

Mohammed Khalandar

GitHub: https://github.com/Mohammedkhalandar
