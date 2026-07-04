# WeatherBroadcast

REST API that fetches weather data from [OpenMeteo](https://api.open-meteo.com/v1/forecast?latitude=52.52&longitude=13.41&hourly=temperature_2m), persists it in SQL Server, and returns the **exact same JSON** without modification.

## Features

- Controller-based API (no Minimal API)
- Client timeout: **5 seconds**
- Every request calls the weather web service first
- On API failure → fallback to cache, then the latest DB record
- First request with no DB data and a failed API call → `null`
- DB writes run as a **background job** (response is not blocked)
- DB reads use `AsNoTracking`

## Project Structure

```
WeatherBroadcast.Api            → Presentation layer (Controllers)
WeatherBroadcast.Application    → Business logic (WeatherService)
WeatherBroadcast.Infrastructure → Data access, HttpClient, background jobs
WeatherBroadcast.Domain         → Entities and interfaces
UnitTest                        → Unit tests
```

## Request Flow

```
GET /api/weather
    │
    ├─ API success (≤ 5s) ──→ cache + background save ──→ return JSON
    │
    └─ API failure
           ├─ cache hit ──→ return
           ├─ DB hit    ──→ warm cache + return
           └─ none      ──→ null
```

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- SQL Server (or [LocalDB](https://learn.microsoft.com/sql/database-engine/configure-windows/sql-server-express-localdb))
- [EF Core tools](https://learn.microsoft.com/ef/core/cli/dotnet): `dotnet tool install --global dotnet-ef`

## Getting Started

### 1. Configure the connection string

Edit `WeatherBroadcast.Api/appsettings.Development.json` and set a valid SQL Server connection string:

```json
"ConnectionStrings": {
  "WeatherBroadcastDbConnectionString": "Server=(localdb)\\MSSQLLocalDB;Database=WeatherBroadcast;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

Adjust `Server`, `Database`, and authentication (`Trusted_Connection` or `User Id` / `Password`) to match your SQL Server setup.

### 2. Apply database migrations (required)

```bash
dotnet restore

dotnet ef database update \
  --project WeatherBroadcast.Infrastructure \
  --startup-project WeatherBroadcast.Api
```

Or in **Package Manager Console** (Visual Studio):

```powershell
Update-Database
```

Expected output: `Done.` or `The database is already up to date.`

If you get a connection error, fix the connection string in step 1 and run the command again.

### 3. Run the API

```bash
dotnet run --project WeatherBroadcast.Api
```

Swagger: `https://localhost:<port>/swagger`

## API

| Method | Route          | Description              |
|--------|----------------|--------------------------|
| GET    | `/api/weather` | Returns weather JSON     |

**Response:** raw OpenMeteo JSON with `Content-Type: application/json`

## Tests

```bash
dotnet test UnitTest/UnitTest.csproj
```
