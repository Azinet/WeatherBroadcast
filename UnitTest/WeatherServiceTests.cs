using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging.Abstractions;
using WeatherBroadcast.Application.Services;
using WeatherBroadcast.Domain.BackgroundJobs;
using WeatherBroadcast.Domain.Entities;
using WeatherBroadcast.Domain.Providers;
using WeatherBroadcast.Domain.Repositories;

namespace UnitTest;

public class WeatherServiceTests
{
    private const string FreshJson = "{\"latitude\":52.52}";
    private const string CachedDbJson = "{\"latitude\":52.52,\"source\":\"db\"}";

    [Fact]
    public async Task GetWeatherDetail_WhenApiSucceeds_ReturnsFreshJsonAndEnqueuesPersistence()
    {
        var queue = new FakePersistenceQueue();
        var repository = new FakeWeatherRepository();
        var service = CreateService(
            provider: _ => Task.FromResult(FreshJson),
            repository: repository,
            queue: queue);

        var result = await service.GetWeatherDetail(CancellationToken.None);

        Assert.Equal(FreshJson, result);
        Assert.Equal(FreshJson, queue.LastEnqueued);
    }

    [Fact]
    public async Task GetWeatherDetail_WhenApiFailsAndDatabaseHasData_ReturnsDatabaseJson()
    {
        var repository = new FakeWeatherRepository { LatestJson = CachedDbJson };
        var service = CreateService(
            provider: _ => throw new HttpRequestException("API unavailable"),
            repository: repository);

        var result = await service.GetWeatherDetail(CancellationToken.None);

        Assert.Equal(CachedDbJson, result);
    }

    [Fact]
    public async Task GetWeatherDetail_WhenApiFailsAndNoDataExists_ReturnsNull()
    {
        var service = CreateService(
            provider: _ => throw new HttpRequestException("API unavailable"),
            repository: new FakeWeatherRepository());

        var result = await service.GetWeatherDetail(CancellationToken.None);

        Assert.Null(result);
    }

    private static WeatherService CreateService(
        Func<CancellationToken, Task<string>> provider,
        FakeWeatherRepository repository,
        FakePersistenceQueue? queue = null)
    {
        return new WeatherService(
            new FakeWeatherProvider(provider),
            repository,
            new MemoryCache(new MemoryCacheOptions()),
            queue ?? new FakePersistenceQueue(),
            NullLogger<WeatherService>.Instance);
    }

    private sealed class FakeWeatherProvider(Func<CancellationToken, Task<string>> handler) : IWeatherProvider
    {
        public Task<string> GetWeatherDetail(CancellationToken cancellationToken) =>
            handler(cancellationToken);
    }

    private sealed class FakeWeatherRepository : IWeatherRepository
    {
        public string? LatestJson { get; set; }

        public Task AddAsync(WeatherData data) => Task.CompletedTask;

        public Task<string> GetLatestJsonAsync(CancellationToken cancellationToken) =>
            Task.FromResult(LatestJson!);
    }

    private sealed class FakePersistenceQueue : IWeatherPersistenceQueue
    {
        public string? LastEnqueued { get; private set; }

        public void Enqueue(string json) => LastEnqueued = json;
    }
}
