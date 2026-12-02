# Task Management System

An N-tier ASP.NET Core Web API for managing tasks using **Entity Framework Core (SQLite)**, the **Repository Pattern**, and **Dependency Injection**.

## Project Architecture (N-Tier)

1. **Core / Domain Layer (`TaskManagement.Core`)**
   - `Entities/TaskItem.cs`: Domain entity with `Id`, `Title` (max 100), `Description` (max 500), `IsCompleted`, `CreatedAt` (default current date), and `DueDate` (optional).
   - `Interfaces/ITaskRepository.cs`: Repository contract defining async CRUD operations (`GetAllAsync`, `GetByIdAsync`, `AddAsync`, `UpdateAsync`, `DeleteAsync`), plus optional filtering by `isCompleted` and sorting by `DueDate`.

2. **Infrastructure Layer (`TaskManagement.Infrastructure`)**
   - `Data/AppDbContext.cs`: EF Core `DbContext` exposing `DbSet<TaskItem> Tasks` and applying entity configurations.
   - `Data/Configurations/TaskItemConfiguration.cs`: Fluent API configuration enforcing `Title` max length (100), `Description` max length (500), and `CreatedAt` default value (`CURRENT_TIMESTAMP`).
   - `Repositories/TaskRepository.cs`: Implements `ITaskRepository` using `AppDbContext` for database operations.

3. **Web / UI Layer (`TaskManagement.Web`)**
   - `Controllers/TasksController.cs`: REST API controller injecting `ITaskRepository` via constructor.
   - `DTOs/CreateTaskDto.cs` & `DTOs/UpdateTaskDto.cs`: Request models with data annotations validation.
   - `Program.cs`: Configures `AppDbContext` with SQLite and registers `ITaskRepository` -> `TaskRepository` in the DI container.

4. **Tests Layer (`TaskManagement.Tests`)**
   - `TaskRepositoryTests.cs`: xUnit tests using EF Core InMemory database to verify all CRUD operations, filtering, and sorting.

## How the Repository & CRUD Operations Work

- **Dependency Injection**: `Program.cs` registers `builder.Services.AddScoped<ITaskRepository, TaskRepository>()`. `TasksController` receives `ITaskRepository` in its constructor.
- **Create (`POST /api/tasks`)**: Accepts `CreateTaskDto`, maps to `TaskItem`, and calls `AddAsync`, returning `201 Created`.
- **Read All (`GET /api/tasks?isCompleted=false&sortByDueDate=true`)**: Calls `GetAllAsync` with optional `isCompleted` filter and `DueDate` sorting.
- **Read By ID (`GET /api/tasks/{id}`)**: Calls `GetByIdAsync`, returning `200 OK` or `404 Not Found`.
- **Update (`PUT /api/tasks/{id}`)**: Accepts `UpdateTaskDto`, calls `UpdateAsync`, returning `200 OK` or `404 Not Found`.
- **Delete (`DELETE /api/tasks/{id}`)**: Calls `DeleteAsync`, returning `204 No Content` or `404 Not Found`.

## Running the Project

```bash
dotnet test
dotnet run --project TaskManagement.Web
```

