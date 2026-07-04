# WeatherBroadcast

REST API that fetches weather data from [OpenMeteo](https://api.openmeteo.com/v1/forecast?latitude=52.52&longitude=13.41&hourly=temperature_2m), persists it in SQL Server, and returns the **exact same JSON** without modification.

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
- SQL Server

## Getting Started

```bash
dotnet restore

dotnet ef database update \
  --project WeatherBroadcast.Infrastructure \
  --startup-project WeatherBroadcast.Api

dotnet run --project WeatherBroadcast.Api
```

Swagger: `https://localhost:<port>/swagger`

## API

| Method | Route          | Description              |
|--------|----------------|--------------------------|
| GET    | `/api/weather` | Returns weather JSON     |

**Response:** raw OpenMeteo JSON with `Content-Type: application/json`

## Configuration

### Development

A default connection string for **LocalDB** is set in `appsettings.Development.json`:

```
Server=(localdb)\MSSQLLocalDB;Database=WeatherBroadcast;Trusted_Connection=True;TrustServerCertificate=True;
```

For staging/production, set the connection string via environment variable (Kubernetes internal hostnames like `*.svc` only work inside the cluster):

```powershell
# Windows PowerShell
$env:ConnectionStrings__WeatherBroadcastDbConnectionString="Server=...;Database=WeatherBroadcast;User Id=...;Password=...;TrustServerCertificate=True;"
```

```bash
# Linux / macOS
export ConnectionStrings__WeatherBroadcastDbConnectionString="Server=...;Database=WeatherBroadcast;User Id=...;Password=...;TrustServerCertificate=True;"
```

## Tests

```bash
dotnet test UnitTest/UnitTest.csproj
```
