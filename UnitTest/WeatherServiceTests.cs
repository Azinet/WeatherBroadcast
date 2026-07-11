using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using WeatherBroadcast.Application.Services;
using WeatherBroadcast.Domain.Entities;
using WeatherBroadcast.Domain.Providers;
using WeatherBroadcast.Domain.Repositories;

namespace UnitTest;

public class WeatherServiceTests
{
    private const string FreshJson = "{\"latitude\":52.52}";
    private const string CachedDbJson = "{\"latitude\":52.52,\"source\":\"db\"}";

    [Fact]
    public async Task GetWeatherDetail_WhenApiSucceeds_ReturnsFreshJsonAndPersistsInBackground()
    {
        var repository = new FakeWeatherRepository();
        var service = CreateService(
            provider: _ => Task.FromResult(FreshJson),
            repository: repository);

        var result = await service.GetWeatherDetail(CancellationToken.None);
        await repository.WaitForAddAsync();

        Assert.Equal(FreshJson, result);
        Assert.Equal(FreshJson, repository.LastAdded?.JsonFile);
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
        FakeWeatherRepository repository)
    {
        return new WeatherService(
            new FakeWeatherProvider(provider),
            repository,
            new MemoryCache(new MemoryCacheOptions()),
            new FakeServiceScopeFactory(repository),
            NullLogger<WeatherService>.Instance);
    }

    private sealed class FakeWeatherProvider(Func<CancellationToken, Task<string>> handler) : IWeatherProvider
    {
        public Task<string> GetWeatherDetail(CancellationToken cancellationToken) =>
            handler(cancellationToken);
    }

    private sealed class FakeWeatherRepository : IWeatherRepository
    {
        private readonly TaskCompletionSource _addCompleted = new(TaskCreationOptions.RunContinuationsAsynchronously);

        public string? LatestJson { get; set; }

        public WeatherData? LastAdded { get; private set; }

        public Task AddAsync(WeatherData data)
        {
            LastAdded = data;
            _addCompleted.TrySetResult();
            return Task.CompletedTask;
        }

        public Task<string> GetLatestJsonAsync(CancellationToken cancellationToken) =>
            Task.FromResult(LatestJson!);

        public Task WaitForAddAsync() => _addCompleted.Task;
    }

    private sealed class FakeServiceScopeFactory(FakeWeatherRepository repository) : IServiceScopeFactory
    {
        public IServiceScope CreateScope() => new FakeServiceScope(repository);
    }

    private sealed class FakeServiceScope(FakeWeatherRepository repository) : IServiceScope
    {
        public IServiceProvider ServiceProvider { get; } = new FakeServiceProvider(repository);

        public void Dispose()
        {
        }
    }

    private sealed class FakeServiceProvider(FakeWeatherRepository repository) : IServiceProvider
    {
        public object? GetService(Type serviceType) =>
            serviceType == typeof(IWeatherRepository) ? repository : null;
    }
}
