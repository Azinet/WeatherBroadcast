namespace WeatherBroadcast.Domain.BackgroundJobs;

public interface IWeatherPersistenceQueue
{
    void Enqueue(string json);
}
