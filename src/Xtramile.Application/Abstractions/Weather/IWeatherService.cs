namespace Xtramile.Application.Abstractions.Weather;

public interface IWeatherService
{
    Task<WeatherReading> GetCurrentAsync(string cityName, string countryCode, CancellationToken ct);
}
