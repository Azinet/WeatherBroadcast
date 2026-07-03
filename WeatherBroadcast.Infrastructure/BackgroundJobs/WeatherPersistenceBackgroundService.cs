using System.Threading.Channels;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace WeatherBroadcast.Infrastructure.BackgroundJobs;

public class WeatherPersistenceBackgroundService : BackgroundService
{
    private readonly ChannelReader<string> _reader;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<WeatherPersistenceBackgroundService> _logger;

    public WeatherPersistenceBackgroundService(
        Channel<string> channel,
        IServiceScopeFactory scopeFactory,
        ILogger<WeatherPersistenceBackgroundService> logger)
    {
        _reader = channel.Reader;
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await foreach (var json in _reader.ReadAllAsync(stoppingToken))
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();
                var repository = scope.ServiceProvider.GetRequiredService<IWeatherRepository>();
                await repository.AddAsync(new WeatherData { JsonFile = json });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to persist weather data in background.");
            }
        }
    }
}
