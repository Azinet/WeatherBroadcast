using System.Threading.Channels;
using WeatherBroadcast.Domain.BackgroundJobs;

namespace WeatherBroadcast.Infrastructure.BackgroundJobs;

public class WeatherPersistenceQueue : IWeatherPersistenceQueue
{
    private readonly ChannelWriter<string> _writer;

    public WeatherPersistenceQueue(Channel<string> channel)
    {
        _writer = channel.Writer;
    }

    public void Enqueue(string json)
    {
        _writer.TryWrite(json);
    }
}
