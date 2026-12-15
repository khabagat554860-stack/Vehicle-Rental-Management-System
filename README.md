# Vehicle Rental Management System

A Windows Forms desktop application for managing vehicles, customers, rental transactions, payments, and basic operational reports.

## Features

- **Dashboard** with total vehicles, active rentals, and revenue summaries
- **Vehicle management** for adding, updating, searching, sorting, and deleting vehicles
- **Customer management** for customer records and driver license information
- **Rental management** for creating rentals and returning vehicles
- **Payment management** for recording rental payments
- **Reports** for viewing rental activity and system data
- **Responsive layout** that adapts the controls as the dashboard is resized

## Technology

| Item | Details |
|---|---|
| Application | C# Windows Forms |
| Framework | .NET Framework 4.8 |
| IDE | Visual Studio 2022 |
| Database | Microsoft SQL Server / SQL Server LocalDB |
| ORM | Entity Framework 6.5.1 |
| UI library | Guna.UI2 WinForms 2.0.5.1 |
| Solution format | `.slnx` |

## Project Structure

```text
Car Rental System/
|-- VehicleRentalSystemFinal.slnx
|-- VehicleRentalSystemFinal/
|   |-- Data/              # EF database context and connection helper
|   |-- Models/            # Admin, customer, vehicle, rental, and payment entities
|   |-- Services/          # Business and data-access services
|   |-- Migrations/        # Entity Framework 6 migrations
|   |-- *Control.cs        # Dashboard management controls
|   |-- *Form.cs           # Application forms
|   |-- App.config         # Database and framework configuration
|   `-- VehicleRentalSystemFinal.csproj
|-- packages/              # Restored NuGet packages
`-- README.md
```

## Prerequisites

- Windows 10 or Windows 11
- Visual Studio 2022 with the **.NET desktop development** workload
- .NET Framework 4.8 Developer Pack
- SQL Server LocalDB

LocalDB is commonly installed with Visual Studio. It can also be verified from a terminal:

```powershell
sqllocaldb info
```

## Getting Started

### 1. Clone or open the project

```powershell
git clone https://github.com/khabagat554860-stack/Vehicle-Rental-Management-System.git
cd "Vehicle-Rental-Management-System"
```

Open `VehicleRentalSystemFinal.slnx` in Visual Studio.

### 2. Restore packages

Visual Studio normally restores NuGet packages automatically. To restore manually:

```powershell
nuget restore VehicleRentalSystemFinal.slnx
```

If `nuget.exe` is not available, use **Build > Restore NuGet Packages** or **Right-click the solution > Restore NuGet Packages**.

### 3. Configure SQL Server LocalDB

The default connection in `VehicleRentalSystemFinal/App.config` is:

```xml
<add name="VehicleRentalDB"
     connectionString="Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=VehicleRentalDB;Integrated Security=True"
     providerName="System.Data.SqlClient" />
```

Keep this setting for the default LocalDB setup. Change `Data Source` if the application must use another SQL Server instance.

### 4. Create or update the database

Open **Tools > NuGet Package Manager > Package Manager Console**, set **Default project** to `VehicleRentalSystemFinal`, and run:

```powershell
Update-Database
```

This applies the migrations in the `Migrations` folder and creates `VehicleRentalDB`.

For a new migration after changing an entity model:

```powershell
Add-Migration YourMigrationName
Update-Database
```

### 5. Build and run

Set `VehicleRentalSystemFinal` as the startup project, then press **F5** or use **Start**.

On startup, the application creates a default administrator record if it does not already exist:

| Field | Value |
|---|---|
| Username | Eren Yeager |
| Email | eren@gmail.com |
| Password | Eren123! |

> The application opens the login form and passes the authenticated administrator identity to the dashboard. Change the default password before deploying the application outside a development environment.

To update the administrator password, open **Settings**, enter the current password, then enter and confirm a new password of at least eight characters. The application verifies the current password and saves the new password using the existing PBKDF2 password-hashing service.

## Usage

1. Use the sidebar to open **Dashboard**, **Vehicles**, **Customers**, **Rentals**, or **Settings**.
2. Add a vehicle and customer before creating a rental.
3. Select a customer and vehicle, enter the rental period, and confirm the rental.
4. Use the rental view to process vehicle returns.
5. Record payments and review dashboard/report information.

## Database Models

- `Admin`: administrator account
- `Vehicle`: vehicle code, brand, model, plate number, daily rate, and status
- `Customer`: customer code, contact information, address, and driver license
- `Rental`: customer and vehicle references, dates, total amount, and status
- `Payment`: rental payment amount, date, method, and status

## Troubleshooting

### LocalDB cannot be found

Start or create the LocalDB instance:

```powershell
sqllocaldb create MSSQLLocalDB
sqllocaldb start MSSQLLocalDB
```

### Database update fails

- Confirm SQL Server LocalDB is running.
- Confirm the `Default project` in Package Manager Console is `VehicleRentalSystemFinal`.
- Review the connection string in `App.config`.
- Rebuild the solution before running `Update-Database`.

### NuGet packages are missing

Restore packages from Visual Studio or the Package Manager Console:

```powershell
Update-Package -Reinstall
```

If restore is unavailable, use the package URLs listed in `packages.config` or restore through Visual Studio.

## License

No license has been specified for this project. Add a license before distributing or publishing the application.
