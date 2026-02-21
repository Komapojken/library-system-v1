# Library System v1

Refactor of exam project Library System v0.

## About the project

This project is a console-based library management system focused on the most common
user actions: loaning and returning books. The menu structure is designed to reflect
real-world usage patterns.

The application is intended for single-user scenarios and runs sequentially, waiting
for user input between operations. For this reason, async/await has not been used, as it
would not provide practical benefits in this context.

Domain logic is separated from the presentation layer, making the system easier to
maintain and possible to extend with a graphical user interface in the future.

## Architecture

- Layered design (UI / Application / Domain / Data)
- DTO-based data transfer
- Entity Framework Core with PostgreSQL

### Requirements and packages

- .NET 9.x
- Microsoft.EntityFrameworkCore.Design --version "9.*"
- Npgsql.EntityFrameworkCore.PostgreSQL --version "9.*"
- EFCore.NamingConventions --version "9.*"
- Docker Desktop

## Refactoring Notes

During refactoring, all console output was removed from the Library service layer.
The service layer now returns only data, while formatting and presentation are handled
entirely in the UI layer.

This separation improves testability, maintainability, and flexibility.

## How to Run

Clone repository.

Make sure Docker desktop is running.

Type this in the root folder:

```bash
docker compose up -d
dotnet restore
dotnet ef database update
dotnet run
```

### Explanation

- docker compose up -d: Starts the database container.
- dotnet restore: Restores and installs required packages.
- dotnet ef database update: Applies migrations to the database.
- dotnet run: Runs the application.

In the menu, you have the choice to load test data to demo the application with.

## Final notes

This project was used as a learning exercise in software architecture, refactoring,
and separation of concerns. The development process provided valuable insights into
building maintainable and extensible systems.

God speed.