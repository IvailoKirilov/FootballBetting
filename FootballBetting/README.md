# EF Core SQL Server Console App (.NET 10)

This project was generated with these setup choices:

- Data workflow: **Code First**
- Database: **FootballBettingDb**
- `appsettings.json`: **Yes**

## Database connection

The connection string is stored in the local .NET User Secrets store, not in this project. The setup wizard uses the configured SQL Server and database name, and prompts for the SQL login and password. User Secrets are intended for development and are not a production secrets manager.

To change it later, run:

```powershell
dotnet user-secrets set "ConnectionStrings:Default" "<your connection string>"
```

Alternatively, set the `ConnectionStrings__Default` environment variable. Environment variables override the local secret.

## Code First

The project includes `Data\AppDbContext.cs`, `Data\AppDbContextFactory.cs`, and a sample `Models\TodoItem.cs`. Create and apply a migration with the Visual Studio Package Manager Console:

```powershell
Add-Migration InitialCreate
Update-Database
```

Or use the EF Core CLI:

```powershell
dotnet ef migrations add InitialCreate
dotnet ef database update
```

## EF Core CLI setup

```powershell
dotnet tool install --global dotnet-ef --version 10.0.15
```

`Microsoft.EntityFrameworkCore.Tools` is also included for Visual Studio Package Manager Console commands.
