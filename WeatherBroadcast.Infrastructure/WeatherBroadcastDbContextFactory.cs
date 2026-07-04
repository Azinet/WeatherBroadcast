using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace WeatherBroadcast.Infrastructure;

public class WeatherBroadcastDbContextFactory : IDesignTimeDbContextFactory<WeatherBroadcastDbContext>
{
    public WeatherBroadcastDbContext CreateDbContext(string[] args)
    {
        var environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Development";

        var configuration = new ConfigurationBuilder()
            .SetBasePath(Path.Combine(Directory.GetCurrentDirectory(), "..", "WeatherBroadcast.Api"))
            .AddJsonFile("appsettings.json", optional: false)
            .AddJsonFile($"appsettings.{environment}.json", optional: true)
            .AddEnvironmentVariables()
            .Build();

        var connectionString = configuration.GetConnectionString("WeatherBroadcastDbConnectionString");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "Connection string 'WeatherBroadcastDbConnectionString' is not configured.");
        }

        var optionsBuilder = new DbContextOptionsBuilder<WeatherBroadcastDbContext>();
        optionsBuilder.UseWeatherBroadcastSqlServer(connectionString);

        return new WeatherBroadcastDbContext(optionsBuilder.Options);
    }
}
