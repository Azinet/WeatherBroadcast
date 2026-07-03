# WeatherBroadcast

REST API برای دریافت اطلاعات آب‌وهوا از [OpenMeteo](https://api.openmeteo.com/v1/forecast?latitude=52.52&longitude=13.41&hourly=temperature_2m)، ذخیره در SQL Server و برگرداندن همان JSON **بدون هیچ تغییری**.

## ویژگی‌ها

- Controller-based API (بدون Minimal API)
- Timeout کلاینت: **5 ثانیه**
- در هر درخواست ابتدا وب‌سرویس صدا زده می‌شود
- در صورت خطای API → fallback به cache و سپس آخرین رکورد DB
- اولین درخواست بدون داده در DB و با خطای API → `null`
- ذخیره در DB به صورت **Background Job** (بدون block کردن response)
- خواندن از DB با `AsNoTracking`

## ساختار پروژه

```
WeatherBroadcast.Api            → لایه Presentation (Controllers)
WeatherBroadcast.Application    → Business Logic (WeatherService)
WeatherBroadcast.Infrastructure → Data Access, HttpClient, Background Jobs
WeatherBroadcast.Domain         → Entities و Interfaces
UnitTest                        → تست‌های واحد
```

## منطق درخواست

```
GET /api/weather
    │
    ├─ API موفق (≤ 5s) ──→ cache + background save ──→ return JSON
    │
    └─ API ناموفق
           ├─ cache دارد ──→ return
           ├─ DB دارد   ──→ cache warm + return
           └─ هیچ‌کدام  ──→ null
```

## پیش‌نیازها

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- SQL Server

## راه‌اندازی

```bash
dotnet restore

dotnet ef database update \
  --project WeatherBroadcast.Infrastructure \
  --startup-project WeatherBroadcast.Api

dotnet run --project WeatherBroadcast.Api
```

Swagger: `https://localhost:<port>/swagger`

## API

| Method | Route           | توضیح                          |
|--------|-----------------|--------------------------------|
| GET    | `/api/weather`  | دریافت JSON آب‌وهوا            |

**نمونه پاسخ:** همان JSON خام OpenMeteo با `Content-Type: application/json`

## تنظیمات

### Development

Connection string پیش‌فرض در `appsettings.Development.json` با `Trusted_Connection` تنظیم شده است.

### Production

Connection string را از طریق environment variable بدهید (نه داخل فایل config):

```powershell
# Windows PowerShell
$env:ConnectionStrings__WeatherBroadcastDbConnectionString="Server=...;Database=WeatherBroadcast;User Id=...;Password=...;TrustServerCertificate=True;"
```

```bash
# Linux / macOS
export ConnectionStrings__WeatherBroadcastDbConnectionString="Server=...;Database=WeatherBroadcast;User Id=...;Password=...;TrustServerCertificate=True;"
```

## تست

```bash
dotnet test UnitTest/UnitTest.csproj
```
