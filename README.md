# DotNetTaskManager

A task and project management RESTful API built with **ASP.NET Core Web API**, **Entity Framework Core**, and **PostgreSQL**.

The project demonstrates a layered architecture, JWT-based authentication, role-based authorization, user-specific data access, and unit testing.

## Features

- **Authentication**
  - User registration and login
  - JWT-based authentication
  - Secure password hashing
  - Token generation and validation

- **Authorization**
  - Role-based access control (`Admin` and `User`)
  - Protected API endpoints
  - Admin-only dashboard endpoint

- **Project Management**
  - Create, read, update, and delete projects
  - Users can access only their own projects

- **Task Management**
  - Create, read, update, and delete tasks
  - Assign tasks to users
  - Set task status, priority, and due date
  - Access control based on project ownership

## Tech Stack

| Technology | Purpose |
|---|---|
| C# | Programming language |
| .NET 10 | Backend framework |
| ASP.NET Core Web API | REST API |
| Entity Framework Core | ORM |
| PostgreSQL | Relational database |
| JWT | Authentication |
| ASP.NET Core Identity PasswordHasher | Password hashing |
| Swagger / OpenAPI | API documentation |
| xUnit | Unit testing |
| Moq | Mocking dependencies |
| Git & GitHub | Version control |

## Architecture

The solution follows a layered architecture to separate business logic, domain models, infrastructure, and API responsibilities.

```text
DotNetTaskManager/
│
├── DotNetTaskManager.Api/
│   ├── Controllers/
│   └── Program.cs
│
├── DotNetTaskManager.Application/
│   ├── DTOs/
│   ├── Features/
│   └── Interfaces/
│
├── DotNetTaskManager.Domain/
│   ├── Constants/
│   └── Entities/
│
├── DotNetTaskManager.Infrastructure/
│   ├── Data/
│   │   ├── Migrations/
│   │   └── Repositories/
│   └── Security/
│
├── DotNetTaskManager.Tests/
│   ├── Application/
│   └── Infrastructure/
│
└── DotNetTaskManager.sln
```

### Layer Responsibilities

- **API:** Handles HTTP requests, controllers, authentication, and authorization.
- **Application:** Contains business logic, services, DTOs, and interfaces.
- **Domain:** Contains core entities and business constants.
- **Infrastructure:** Implements database access, repositories, password hashing, and JWT token generation.
- **Tests:** Contains unit tests for application and infrastructure services.

## Getting Started

### Prerequisites

- .NET 10 SDK
- PostgreSQL
- Visual Studio Code or another .NET-compatible IDE

### 1. Clone the repository

```bash
git clone https://github.com/dilannbozkurt/DotNetTaskManager.git
cd DotNetTaskManager
```

### 2. Configure User Secrets

Configure the API project's local secrets:

```bash
dotnet user-secrets init --project DotNetTaskManager.Api
```

Set your PostgreSQL connection string:

```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=dotnet_task_manager;Username=YOUR_USERNAME;Password=YOUR_PASSWORD" --project DotNetTaskManager.Api
```

Configure JWT settings:

```bash
dotnet user-secrets set "Jwt:Key" "YOUR_BASE64_ENCODED_SECRET_KEY" --project DotNetTaskManager.Api
dotnet user-secrets set "Jwt:Issuer" "DotNetTaskManager" --project DotNetTaskManager.Api
dotnet user-secrets set "Jwt:Audience" "DotNetTaskManagerClient" --project DotNetTaskManager.Api
```

Replace the database credentials and JWT key with your own local values. Never commit real secrets to source control.

### 3. Apply database migrations

```bash
dotnet ef database update --project DotNetTaskManager.Infrastructure --startup-project DotNetTaskManager.Api
```

### 4. Run the API

```bash
dotnet run --project DotNetTaskManager.Api
```

Open the Swagger UI using the URL shown in the terminal.

### 5. Run the tests

```bash
dotnet test
```

## Testing

The project includes unit tests for authentication, project management, task management, password hashing, and JWT token generation.

**Current test result: 36 passed, 0 failed.**

Test framework: xUnit
Mocking library: Moq

## API Overview

| Method | Endpoint | Description |
|---|---|---|
| POST | `/api/auth/register` | Register a new user |
| POST | `/api/auth/login` | Authenticate a user |
| GET | `/api/auth/me` | Get authenticated user information |
| POST | `/api/projects` | Create a project |
| GET | `/api/projects` | Get user's projects |
| GET | `/api/projects/{id}` | Get project details |
| PUT | `/api/projects/{id}` | Update a project |
| DELETE | `/api/projects/{id}` | Delete a project |
| POST | `/api/tasks` | Create a task |
| GET | `/api/tasks/project/{projectId}` | Get project tasks |
| GET | `/api/tasks/{id}` | Get task details |
| PUT | `/api/tasks/{id}` | Update a task |
| DELETE | `/api/tasks/{id}` | Delete a task |
| GET | `/api/admin/dashboard` | Access admin dashboard |

All project and task endpoints require authentication. Access is restricted according to project ownership. The admin dashboard requires the `Admin` role.

## Author

**Dilan Bozkurt**

- GitHub: [github.com/dilannbozkurt](https://github.com/dilannbozkurt)
- LinkedIn: [linkedin.com/in/dilan-yilmaz-fullstack](https://www.linkedin.com/in/dilan-yilmaz-fullstack/)
