using Microsoft.Extensions.Options;
using WeatherBroadcast.Domain.Providers;
using WeatherBroadcast.Infrastructure.Configuration;

namespace WeatherBroadcast.Infrastructure.Providers;

public class WeatherProvider : IWeatherProvider
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly WeatherApiConfig _weatherApiConfig;

    public WeatherProvider(IHttpClientFactory httpClientFactory, IOptions<WeatherApiConfig> weatherApiConfig)
    {
        _httpClientFactory = httpClientFactory;
        _weatherApiConfig = weatherApiConfig.Value;
    }

    public async Task<string> GetWeatherDetail(CancellationToken cancellationToken)
    {
        var client = _httpClientFactory.CreateClient("weatherService");
        var response = await client.GetAsync(_weatherApiConfig.Url, cancellationToken);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadAsStringAsync(cancellationToken);
    }
}
