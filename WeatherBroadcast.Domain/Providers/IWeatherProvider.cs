namespace WeatherBroadcast.Domain.Providers;

public interface IWeatherProvider
{
    Task<string> GetWeatherDetail(CancellationToken cancellationToken);
}
