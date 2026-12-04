namespace Xtramile.Infrastructure.Weather;

public sealed class OpenWeatherOptions
{
    public const string SectionName = "OpenWeather";

    public string BaseUrl { get; set; } = "https://api.openweathermap.org";

    public string? ApiKey { get; set; }

    public int TimeoutSeconds { get; set; } = 10;
}
