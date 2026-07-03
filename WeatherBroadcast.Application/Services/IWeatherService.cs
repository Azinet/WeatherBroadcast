namespace WeatherBroadcast.Application.Services;

public interface IWeatherService
{
    Task<string> GetWeatherDetail(CancellationToken cancellationToken);
}
