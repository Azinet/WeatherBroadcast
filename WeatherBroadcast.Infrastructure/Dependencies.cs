using Microsoft.Extensions.Options;
using WeatherBroadcast.Infrastructure.Configuration;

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

        services.AddOptions<WeatherApiConfig>()
            .Bind(appSettings.GetSection(WeatherApiConfig.SectionName))
            .Validate(
                config => !string.IsNullOrWhiteSpace(config.Url),
                $"{WeatherApiConfig.SectionName}:Url is not configured.")
            .ValidateOnStart();

        services.AddHttpClient("weatherService", client =>
        {
            client.Timeout = TimeSpan.FromSeconds(5);
        });

        services.AddMemoryCache();

        services.AddScoped<IWeatherRepository, WeatherRepository>();
        services.AddScoped<IWeatherProvider, WeatherProvider>();
        services.AddDbContext<WeatherBroadcastDbContext>(options =>
            options.UseWeatherBroadcastSqlServer(connectionString));
    }
}
