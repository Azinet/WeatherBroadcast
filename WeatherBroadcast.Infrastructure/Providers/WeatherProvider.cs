using Microsoft.Extensions.Options;
using Polly;
using Polly.Retry;
using WeatherBroadcast.Domain.Providers;
using WeatherBroadcast.Infrastructure.Configuration;

namespace WeatherBroadcast.Infrastructure.Providers;

public class WeatherProvider : IWeatherProvider
{
    private static readonly ResiliencePipeline<string> RetryPipeline = new ResiliencePipelineBuilder<string>()
        .AddRetry(new RetryStrategyOptions<string>
        {
            MaxRetryAttempts = 3,
            Delay = TimeSpan.FromMilliseconds(200),
            BackoffType = DelayBackoffType.Exponential,
            UseJitter = true,
            ShouldHandle = new PredicateBuilder<string>()
                .Handle<HttpRequestException>()
                .Handle<TaskCanceledException>(ex => !ex.CancellationToken.IsCancellationRequested)
        })
        .Build();

    private readonly IHttpClientFactory _httpClientFactory;
    private readonly WeatherApiConfig _weatherApiConfig;

    public WeatherProvider(IHttpClientFactory httpClientFactory, IOptions<WeatherApiConfig> weatherApiConfig)
    {
        _httpClientFactory = httpClientFactory;
        _weatherApiConfig = weatherApiConfig.Value;
    }

    public async Task<string> GetWeatherDetail(CancellationToken cancellationToken) =>
        await RetryPipeline.ExecuteAsync(async ct =>
        {
            var client = _httpClientFactory.CreateClient("weatherService");
            using var response = await client.GetAsync(_weatherApiConfig.Url, ct);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsStringAsync(ct);
        }, cancellationToken);
}
