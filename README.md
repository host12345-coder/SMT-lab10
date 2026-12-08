# lab_10_PMS_API

A RESTful Product Management System API built with ASP.NET Core 10 and Entity Framework Core. It provides CRUD operations for products and uses SQL Server for data persistence.

## Tech Stack

- C# / ASP.NET Core 10
- Entity Framework Core 8
- SQL Server / LocalDB
- Swagger / OpenAPI
- Visual Studio solution format (`.slnx`)

## Features

- Create, read, update, and delete products
- Entity Framework Core database integration
- SQL Server database support
- Swagger/OpenAPI documentation in development
- REST client HTTP examples

## Project Structure

```text
lab_10_PMS_API/
├── Controllers/
│   ├── ProductsController.cs
│   └── WeatherForecastController.cs
├── Data/
│   └── AppDbContext.cs
├── Models/
│   └── Product.cs
├── Properties/
├── appsettings.json
├── appsettings.Development.json
├── lab_10_PMS_API.csproj
└── Program.cs
```

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- SQL Server or SQL Server LocalDB
- Visual Studio 2022 or later, or VS Code

## Getting Started

### 1. Clone the repository

```bash
git clone https://github.com/host12345-coder/SMT-lab10.git
cd SMT-lab10
```

### 2. Configure the database

The default connection is configured in `lab_10_PMS_API/appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=(LocalDB)\\MSSQLLocalDB;Initial Catalog=lab_10_PMS_API_DB;Integrated Security=True;Pooling=False;Encrypt=True;Trust Server Certificate=False"
  }
}
```

Update `DefaultConnection` if you use a different SQL Server instance or database name.

### 3. Apply database migrations

Run the following commands from the repository root if migrations are available:

```bash
dotnet ef migrations add InitialCreate --project lab_10_PMS_API
dotnet ef database update --project lab_10_PMS_API
```

Install the EF CLI tool if needed:

```bash
dotnet tool install --global dotnet-ef
```

### 4. Run the API

```bash
dotnet run --project lab_10_PMS_API
```

When running in the Development environment, Swagger/OpenAPI should be available from the address shown in the terminal, typically at `/openapi` or the Swagger UI route configured by the launch profile.

## API Endpoints

| Method | Route | Description |
|---|---|---|
| `GET` | `/api/Products` | Get all products |
| `GET` | `/api/Products/{id}` | Get a product by ID |
| `POST` | `/api/Products` | Create a product |
| `PUT` | `/api/Products/{id}` | Update a product |
| `DELETE` | `/api/Products/{id}` | Delete a product |
| `GET` | `/weatherforecast` | Get sample weather forecast data |

Check `lab_10_PMS_API/lab_10_PMS_API.http` for example HTTP requests.

## Build

```bash
dotnet build lab_10_PMS_API.slnx
```

## Run with Visual Studio

1. Open `lab_10_PMS_API.slnx`.
2. Set `lab_10_PMS_API` as the startup project.
3. Press `F5` or select **Run**.

## License

No license has been specified for this repository.
