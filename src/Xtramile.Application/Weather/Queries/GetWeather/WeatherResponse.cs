namespace Xtramile.Application.Weather.Queries.GetWeather;

public sealed record WeatherResponse(
    LocationDto Location,
    DateTimeOffset ObservedAtUtc,
    SkyDto Sky,
    TemperatureDto Temperature,
    TemperatureDto FeelsLike,
    TemperatureDto? DewPoint,
    int HumidityPercent,
    WindDto Wind,
    int? VisibilityMeters,
    int PressureHpa);

public sealed record LocationDto(string City, string Country, string CountryCode);

public sealed record SkyDto(string Condition, string Description, string Icon);

public sealed record TemperatureDto(double Celsius, double Fahrenheit);

public sealed record WindDto(double SpeedKph, int? DirectionDegrees, string? DirectionCompass);
