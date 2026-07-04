using Microsoft.EntityFrameworkCore;

namespace WeatherBroadcast.Infrastructure;

public static class DbContextConfiguration
{
    public static DbContextOptionsBuilder UseWeatherBroadcastSqlServer(
        this DbContextOptionsBuilder options,
        string connectionString)
    {
        return options.UseSqlServer(connectionString, sql =>
            sql.EnableRetryOnFailure(maxRetryCount: 5, maxRetryDelay: TimeSpan.FromSeconds(10), errorNumbersToAdd: null));
    }
}
