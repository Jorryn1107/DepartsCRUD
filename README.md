## DepartsCRUD

Full-stack .NET 9 solution for managing Departments and Employees.

- Web API (minimal APIs) in `WebApi/` with JWT auth, EF Core, and Swagger
- MVC/Razor app in `DepartsCRUD/` that consumes the API

### Prerequisites

- **.NET SDK 9.0**
- **SQL Server** running locally (e.g., Docker)

Optional: Docker command to start SQL Server locally:

```bash
docker run -e "ACCEPT_EULA=Y" -e "MSSQL_SA_PASSWORD=myPassword123!" \
  -p 1433:1433 --name sqlserver -d mcr.microsoft.com/mssql/server:2022-latest
```

### Configuration

#### Web API (`WebApi/`)

- Connection string is configured in `WebApi/appsettings.Development.json` under `ConnectionStrings:CompanyManagement`.
- JWT signing key is under `ClientAuthentication:SecurityKey`.
- Default dev port: `http://localhost:5065` (see `WebApi/Properties/launchSettings.json`).

Seeding: `WebApi/Data/CompanyDbContext.cs` seeds initial `Department` and `Employee` data on first migration.

#### MVC App (`DepartsCRUD/`)

- Calls the API via an `HttpClient` named `ApiEndpoint` with base address `http://localhost:5065/` (see `DepartsCRUD/Program.cs`).
- Stores API client credentials in `DepartsCRUD/appsettings.Development.json` under `WebApi`.
- Default dev port: `https://localhost:5186` (see `DepartsCRUD/Properties/launchSettings.json`).

### First-time Setup

1) Restore and build

```bash
dotnet restore
dotnet build
```

2) Create database and apply migrations (Web API)

```bash
cd WebApi
dotnet ef database update
cd ..
```

If you do not have the EF tools installed:

```bash
dotnet tool install --global dotnet-ef
```

3) Verify SQL Server connectivity

Ensure the connection string in `WebApi/appsettings.Development.json` matches your local SQL Server instance. The repo uses:

```json
{
  "ConnectionStrings": {
    "CompanyManagement": "Server=localhost,1433;Database=WebApi;User Id=sa;Password=myPassword123!;TrustServerCertificate=True;"
  }
}
```

### Run the apps (two terminals)

1) Start the Web API

```bash
cd WebApi
dotnet run
```

Dev features:
- Swagger UI: `http://localhost:5065/swagger` (endpoint configured via `AddOpenApi` and `UseSwaggerUI`)

2) Start the MVC app

```bash
cd DepartsCRUD
dotnet run
```

Then open the browser at `https://localhost:5186`.

### Authentication

The API uses JWT Bearer authentication. Obtain a token via the login endpoint using client credentials.

- Token endpoint: `POST http://localhost:5065/account/login`
- Valid clients (from `WebApi/Endpoints/AccountEndpoints.cs`):
  - `ClientId`: `web-app-001`, `ClientSecret`: `zaqxsw123` → Role: `Admin`
  - `ClientId`: `web-app-002`, `ClientSecret`: `zaqxsw123` → Role: `User`

Example request:

```bash
curl -X POST http://localhost:5065/account/login \
  -H "Content-Type: application/json" \
  -d '{"ClientId":"web-app-001","ClientSecret":"zaqxsw123"}'
```

Response:

```json
{
  "access_token": "<JWT>",
  "expires_at": "2025-01-01T00:30:00Z"
}
```

Use the token in `Authorization: Bearer <JWT>` when calling secured endpoints. The MVC app automatically logs in to the API using credentials from `DepartsCRUD/appsettings.Development.json` and forwards the JWT via `JWTAuthenticationHandler`.

### API Overview

Minimal APIs are mapped in `WebApi/Program.cs`:
- `app.MapAccountEndpoints()`
- `app.MapEmployeeEndpoints()`
- `app.MapDepartmentEndpoints()`

Explore via Swagger at `http://localhost:5065/swagger`.

### Data Model

EF Core DbContext: `WebApi/Data/CompanyDbContext.cs` with entities:
- `Department 1..* Employee` relationship
- Seeded Departments: Sales, Engineering, QA
- Seeded Employees: sample records across departments

### MVC App (UI)

- Controllers and views in `DepartsCRUD/Controllers` and `DepartsCRUD/Views`
- Razor Pages under `DepartsCRUD/Pages/Employees`
- Cookie auth for the web app, with role-based policy `AdminOnly`

### Environment Notes

- Development settings are in each project's `appsettings.Development.json` and are used when `ASPNETCORE_ENVIRONMENT=Development`.
- The MVC app targets the API at `http://localhost:5065/`. If you change the API port, update:
  - `DepartsCRUD/Program.cs` (`BaseAddress`)
  - `DepartsCRUD/appsettings.Development.json` if you mirror URL there

### Common Issues

- Cannot connect to SQL Server: ensure the container is running and port 1433 is free.
- 401 from API: verify you are sending the Bearer token and that the JWT signing key in the API matches configuration.
- CORS is not required for server-to-server calls; the MVC app uses server-side `HttpClient`.

### Scripts and Useful Commands

```bash
# Run Web API
dotnet run --project WebApi/WebApi.csproj

# Run MVC app
dotnet run --project DepartsCRUD/DepartsCRUD.csproj

# Apply migrations
dotnet ef database update --project WebApi/WebApi.csproj
```

### License

MIT (or your preferred license). Replace this section as needed.


