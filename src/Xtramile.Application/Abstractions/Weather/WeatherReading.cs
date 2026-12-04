namespace Xtramile.Application.Abstractions.Weather;

/// <summary>
/// Raw imperial reading returned by a weather provider. Conversion to Celsius happens above
/// this boundary, in the domain model.
/// </summary>
public sealed record WeatherReading(
    double TemperatureFahrenheit,
    double FeelsLikeFahrenheit,
    int HumidityPercent,
    double WindSpeedMph,
    int? WindDirectionDegrees,
    int? VisibilityMeters,
    int PressureHpa,
    string Condition,
    string Description,
    string Icon,
    DateTimeOffset ObservedAtUtc);
