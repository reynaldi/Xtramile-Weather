using Xtramile.Domain.Weather;

namespace Xtramile.Application.Weather.Queries.GetWeather;

internal static class WeatherResponseMapper
{
    public static WeatherResponse ToResponse(WeatherSnapshot snapshot)
        => new(
            new LocationDto(snapshot.CityName, snapshot.CountryName, snapshot.CountryCode),
            snapshot.ObservedAtUtc,
            new SkyDto(snapshot.Sky.Condition, snapshot.Sky.Description, snapshot.Sky.Icon),
            ToTemperatureDto(snapshot.Temperature),
            ToTemperatureDto(snapshot.FeelsLike),
            snapshot.DewPoint is { } dewPoint ? ToTemperatureDto(dewPoint) : null,
            snapshot.Humidity.Percent,
            new WindDto(
                Math.Round(snapshot.Wind.SpeedKph, 1, MidpointRounding.AwayFromZero),
                snapshot.Wind.DirectionDegrees,
                snapshot.Wind.DirectionCompass),
            snapshot.VisibilityMeters,
            snapshot.PressureHpa);

    private static TemperatureDto ToTemperatureDto(Temperature temperature)
        => new(
            Math.Round(temperature.Celsius, 1, MidpointRounding.AwayFromZero),
            Math.Round(temperature.Fahrenheit, 1, MidpointRounding.AwayFromZero));
}
