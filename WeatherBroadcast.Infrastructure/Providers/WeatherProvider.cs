using WeatherBroadcast.Domain.Providers;

namespace WeatherBroadcast.Infrastructure.Providers;

public class WeatherProvider : IWeatherProvider
{
    public const string WeatherApiUrl =
        "https://api.open-meteo.com/v1/forecast?latitude=52.52&longitude=13.41&hourly=temperature_2m";

    private readonly IHttpClientFactory _httpClientFactory;

    public WeatherProvider(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    public async Task<string> GetWeatherDetail(CancellationToken cancellationToken)
    {
        var client = _httpClientFactory.CreateClient("weatherService");
        var response = await client.GetAsync(WeatherApiUrl, cancellationToken);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadAsStringAsync(cancellationToken);
    }
}
