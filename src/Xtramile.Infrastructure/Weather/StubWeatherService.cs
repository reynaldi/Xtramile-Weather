using Xtramile.Application.Abstractions.Weather;

namespace Xtramile.Infrastructure.Weather;

/// <summary>
/// Deterministic, offline stand-in for OpenWeatherMap. Used in Development when
/// <c>Weather:Provider</c> is <c>Stub</c>, and never in Production.
/// </summary>
public sealed class StubWeatherService(TimeProvider timeProvider) : IWeatherService
{
    private static readonly string[] Conditions = ["Clear", "Clouds", "Rain", "Drizzle", "Mist"];

    private static readonly string[] Descriptions =
        ["clear sky", "scattered clouds", "light rain", "light drizzle", "mist"];

    private static readonly string[] Icons = ["01d", "03d", "10d", "09d", "50d"];

    public Task<WeatherReading> GetCurrentAsync(
        string cityName,
        string countryCode,
        CancellationToken ct)
    {
        var hash = StableHash($"{cityName.Trim()}|{countryCode.Trim().ToUpperInvariant()}");
        var temperatureFahrenheit = 50d + (hash % 400) / 10d;
        var conditionIndex = hash % Conditions.Length;

        var reading = new WeatherReading(
            TemperatureFahrenheit: temperatureFahrenheit,
            FeelsLikeFahrenheit: temperatureFahrenheit + 2d + (hash % 50) / 10d,
            HumidityPercent: 40 + (hash % 51),
            WindSpeedMph: 2d + (hash % 151) / 10d,
            WindDirectionDegrees: hash % 360,
            VisibilityMeters: 5000 + (hash % 5001),
            PressureHpa: 990 + (hash % 31),
            Condition: Conditions[conditionIndex],
            Description: Descriptions[conditionIndex],
            Icon: Icons[conditionIndex],
            ObservedAtUtc: timeProvider.GetUtcNow());

        return Task.FromResult(reading);
    }

    private static int StableHash(string value)
    {
        unchecked
        {
            var hash = 17;
            foreach (var character in value)
            {
                hash = (hash * 31) + character;
            }

            return hash & 0x7FFFFFFF;
        }
    }
}
