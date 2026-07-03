

namespace WeatherBroadcast.Infrastructure.Repositories;

public class WeatherRepository : IWeatherRepository
{
    private readonly WeatherBroadcastDbContext _context;

    public WeatherRepository(WeatherBroadcastDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(WeatherData weatherData)
    {
        await _context.WeatherData.AddAsync(weatherData);
        await _context.SaveChangesAsync();
    }

    public async Task<string> GetLatestJsonAsync(CancellationToken cancellationToken)
    {
        var weatherData = await _context.WeatherData
            .AsNoTracking()
            .OrderByDescending(e => e.Id)
            .FirstOrDefaultAsync(cancellationToken);

        return weatherData?.JsonFile;
    }
}
