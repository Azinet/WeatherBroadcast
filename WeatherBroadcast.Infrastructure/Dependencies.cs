using System.Threading.Channels;
using Microsoft.Extensions.Hosting;
using WeatherBroadcast.Domain.BackgroundJobs;
using WeatherBroadcast.Infrastructure.BackgroundJobs;

namespace WeatherBroadcast.Infrastructure;

public static class Dependencies
{
    public static void InstallServices(IServiceCollection services, IConfiguration appSettings)
    {
        var connectionString = appSettings.GetConnectionString("WeatherBroadcastDbConnectionString");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "Connection string 'WeatherBroadcastDbConnectionString' is not configured. " +
                "Set it via appsettings or environment variable ConnectionStrings__WeatherBroadcastDbConnectionString.");
        }

        services.AddHttpClient("weatherService", client =>
        {
            client.Timeout = TimeSpan.FromSeconds(5);
        });

        services.AddMemoryCache();
        services.AddSingleton(Channel.CreateUnbounded<string>(new UnboundedChannelOptions
        {
            SingleReader = true,
            SingleWriter = false
        }));
        services.AddSingleton<IWeatherPersistenceQueue, WeatherPersistenceQueue>();
        services.AddHostedService<WeatherPersistenceBackgroundService>();

        services.AddScoped<IWeatherRepository, WeatherRepository>();
        services.AddScoped<IWeatherProvider, WeatherProvider>();
        services.AddDbContext<WeatherBroadcastDbContext>(options =>
            options.UseWeatherBroadcastSqlServer(connectionString));
    }
}
