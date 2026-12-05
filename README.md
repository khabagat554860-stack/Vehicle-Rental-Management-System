# Vehicle Rental System

## 1. Project Overview

The Vehicle Rental System is a C# Windows desktop application designed exclusively for administrators to manage vehicle rental operations.

The application uses Entity Framework Code First for database management and SQL Server for data storage.

## 2. Technologies and Requirements

| Technology | Version / Type |
|---|---|
| Visual Studio | Visual Studio 2022 |
| C# | C# |
| .NET Framework | 4.8 |
| Database | SQL Server |
| ORM | Entity Framework |
| Package Manager | NuGet |
| Database Approach | Code First |

## 3. Project Setup

### Step 1: Create the Project

1. Open Visual Studio.
2. Select **Create a new project**.
3. Choose **Windows Forms App (.NET Framework)**.
4. Set the project name to `VehicleRentalSystemFinal`.
5. Select **.NET Framework 4.8**.
6. Click Create.

### Step 2: Install Required NuGet Packages

Open:

**Tools → NuGet Package Manager → Package Manager Console**

Install the following package:

```powershell
Install-Package EntityFramework
```

This package provides:
- Entity Framework ORM.
- Code First development.
- Database migrations.
- Database context functionality.

**Important:** This project uses .NET Framework 4.8 with Entity Framework 6. Do not install Entity Framework Core packages (`Microsoft.EntityFrameworkCore`) because they are intended for a different framework setup.

### Step 3: Configure the Database Connection

Open `App.config` and add the following connection string inside the `<configuration>` element:

```xml
<connectionStrings>
    <add name="DefaultConnection"
         connectionString="Data Source=YOUR_SERVER_NAME;Initial Catalog=VehicleRentalDB;Integrated Security=True"
         providerName="System.Data.SqlClient" />
</connectionStrings>
```

Replace `YOUR_SERVER_NAME` with your SQL Server instance name.

Example:

```text
Data Source=.;Initial Catalog=VehicleRentalDB;Integrated Security=True
```

### Step 4: Create the Database Context

Create a folder named `Data`.

Inside it, create `ApplicationDbContext.cs`:

```csharp
using System.Data.Entity;
using VehicleRentalSystemFinal.Models;

namespace VehicleRentalSystemFinal.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext()
            : base("DefaultConnection")
        {
        }

        public DbSet<Admin> Admins { get; set; }
    }
}
```

### Step 5: Create the Admin Model

Create a folder named `Models`.

Inside it, create `Admin.cs`:

```csharp
namespace VehicleRentalSystemFinal.Models
{
    public class Admin
    {
        public int AdminId { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
    }
}
```

### Step 6: Enable Database Migrations

In Package Manager Console, run:

```powershell
Enable-Migrations
```

Create the initial migration:

```powershell
Add-Migration InitialCreate
```

Apply the migration to the database:

```powershell
Update-Database
```

### Step 7: Verify Database

Open SQL Server Management Studio (SSMS).

1. Connect to your SQL Server instance.
2. Find the `VehicleRentalDB` database.
3. Expand Tables.
4. Verify that the `Admins` table exists.

## 4. Database Migration Commands

Use these commands whenever database models change.

| Command | Purpose |
|---|---|
| `Add-Migration MigrationName` | Creates a migration |
| `Update-Database` | Applies migrations |
| `Get-Migrations` | Lists existing migrations |
| `Update-Database -Verbose` | Displays detailed migration execution |

Example:

```powershell
Add-Migration RenameAdminFullNameToUsername
Update-Database
```

Review generated migrations before applying them, especially when renaming columns, to preserve existing data.

## 5. Current Project Structure

```text
VehicleRentalSystemFinal/
│
├── Models/
│   └── Admin.cs
│
├── Data/
│   └── ApplicationDbContext.cs
│
├── Services/
│   └── LoginService.cs
│
├── Migrations/
│
├── App.config
│
├── Properties/
│
└── README.md
```

## 6. Planned System Features

- Administrator Login
- Dashboard
- Customer Management (CRUD)
- Vehicle Management (CRUD)
- Rental Management (CRUD)
- Rental History
- Reports

## 7. Current Development Progress

- [x] Create Windows Forms project.
- [x] Configure .NET Framework 4.8.
- [x] Install Entity Framework.
- [x] Configure database connection.
- [x] Create Admin model.
- [x] Scaffold initial database migration.
- [ ] Complete Admin model migration update.
- [ ] Implement Login Service.
- [ ] Implement CRUD operations.
- [ ] Complete dashboard and management forms.

## 8. Important Notes

- The system is exclusively for administrators.
- Customers do not register or log in.
- Customer records are managed by administrators.
- Use Entity Framework 6 rather than Entity Framework Core.
- Always build the project successfully before creating migrations.
- Avoid storing plain-text passwords. Use secure password hashing for authentication.

