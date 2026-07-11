namespace WeatherBroadcast.Infrastructure.Configuration;

public class WeatherApiConfig
{
    public const string SectionName = "WeatherApiConfig";

    public string Url { get; set; } = string.Empty;
}
