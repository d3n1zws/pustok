---
name: efcore
description: Use for every project change in this .NET 10 application. Build the project, create an EF Core migration, and update the SQL Server database after each change.
---

# EF Core Workflow

Use this workflow for every code or project change in the Pustok application.

## Required order

1. Build the project.
2. Add an EF Core migration for the change.
3. Apply the migration to the SQL Server database.

Do not skip a step. If a step fails, stop and report the exact error instead of continuing.

## Commands

Run commands from the directory containing `Pustok.csproj`:

```powershell
dotnet build .\Pustok.csproj

dotnet ef migrations add <MigrationName> --project .\Pustok.csproj --startup-project .\Pustok.csproj

dotnet ef database update --project .\Pustok.csproj --startup-project .\Pustok.csproj
```

Use a concise PascalCase migration name that describes the change, such as `AddProductEntity` or `UpdateProductPrice`.

## Preconditions

- Use the SQL Server EF Core provider already referenced by the project.
- Confirm that the project has a registered `DbContext` and a SQL Server connection string before creating a migration.
- Ensure the `dotnet-ef` tool is available and compatible with the project's EF Core major version.
- Never commit secrets in `appsettings.json`; use user secrets or environment variables for local connection strings when appropriate.

## Failure handling

- If build fails, fix the compilation errors before creating a migration.
- If migration creation fails because no `DbContext` or connection configuration exists, report that prerequisite and do not fabricate a migration.
- If database update fails, preserve the generated migration, report the database error, and do not claim the change was applied.
- Review the generated migration before applying it, especially for destructive operations.

## Validation

After the database update succeeds, verify that the migration is present in the project's `Migrations` directory and that the application still builds successfully.
