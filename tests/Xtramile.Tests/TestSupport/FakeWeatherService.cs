using Xtramile.Application.Abstractions.Weather;

namespace Xtramile.Tests.TestSupport;

public sealed class FakeWeatherService : IWeatherService
{
    public static WeatherReading DefaultReading { get; } = new(
        TemperatureFahrenheit: 86d,
        FeelsLikeFahrenheit: 91.4d,
        HumidityPercent: 70,
        WindSpeedMph: 8.1d,
        WindDirectionDegrees: 120,
        VisibilityMeters: 10000,
        PressureHpa: 1008,
        Condition: "Clouds",
        Description: "scattered clouds",
        Icon: "03d",
        ObservedAtUtc: new DateTimeOffset(2026, 12, 4, 7, 0, 0, TimeSpan.Zero));

    public WeatherReading Reading { get; set; } = DefaultReading;

    public Exception? ExceptionToThrow { get; set; }

    public int CallCount { get; private set; }

    public Task<WeatherReading> GetCurrentAsync(
        string cityName,
        string countryCode,
        CancellationToken ct)
    {
        CallCount++;

        if (ExceptionToThrow is not null)
        {
            throw ExceptionToThrow;
        }

        return Task.FromResult(Reading);
    }
}
