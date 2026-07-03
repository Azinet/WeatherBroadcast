
namespace WeatherBroadcast.Application.Services;

public class WeatherService : IWeatherService
{
    private const string CacheKey = "WeatherBroadcastResult";
    private static readonly TimeSpan ClientTimeout = TimeSpan.FromSeconds(5);

    private readonly IWeatherProvider _weatherProvider;
    private readonly IWeatherRepository _weatherRepository;
    private readonly IMemoryCache _memoryCache;
    private readonly IWeatherPersistenceQueue _persistenceQueue;
    private readonly ILogger<WeatherService> _logger;

    public WeatherService(
        IWeatherProvider weatherProvider,
        IWeatherRepository weatherRepository,
        IMemoryCache memoryCache,
        IWeatherPersistenceQueue persistenceQueue,
        ILogger<WeatherService> logger)
    {
        _weatherProvider = weatherProvider;
        _weatherRepository = weatherRepository;
        _memoryCache = memoryCache;
        _persistenceQueue = persistenceQueue;
        _logger = logger;
    }

    public async Task<string> GetWeatherDetail(CancellationToken cancellationToken)
    {
        var dbTask = _weatherRepository.GetLatestJsonAsync(cancellationToken);

        using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeoutCts.CancelAfter(ClientTimeout);

        try
        {
            var freshJson = await _weatherProvider.GetWeatherDetail(timeoutCts.Token);
            if (!string.IsNullOrWhiteSpace(freshJson))
            {
                _memoryCache.Set(CacheKey, freshJson);
                _persistenceQueue.Enqueue(freshJson);
                return freshJson;
            }
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Weather API call failed. Falling back to cache or database.");
        }

        if (_memoryCache.TryGetValue(CacheKey, out string cachedJson))
            return cachedJson;

        var dbJson = await dbTask;
        if (!string.IsNullOrWhiteSpace(dbJson))
            _memoryCache.Set(CacheKey, dbJson);

        return dbJson;
    }
}
