using Xtramile.Domain.Common;

namespace Xtramile.Domain.Weather;

public sealed record WeatherSnapshot
{
    private WeatherSnapshot(
        string cityName,
        string countryName,
        string countryCode,
        DateTimeOffset observedAtUtc,
        Temperature temperature,
        Temperature feelsLike,
        Temperature? dewPoint,
        RelativeHumidity humidity,
        Wind wind,
        int? visibilityMeters,
        int pressureHpa,
        SkyCondition sky)
    {
        CityName = cityName;
        CountryName = countryName;
        CountryCode = countryCode;
        ObservedAtUtc = observedAtUtc;
        Temperature = temperature;
        FeelsLike = feelsLike;
        DewPoint = dewPoint;
        Humidity = humidity;
        Wind = wind;
        VisibilityMeters = visibilityMeters;
        PressureHpa = pressureHpa;
        Sky = sky;
    }

    public string CityName { get; }

    public string CountryName { get; }

    public string CountryCode { get; }

    public DateTimeOffset ObservedAtUtc { get; }

    public Temperature Temperature { get; }

    public Temperature FeelsLike { get; }

    public Temperature? DewPoint { get; }

    public RelativeHumidity Humidity { get; }

    public Wind Wind { get; }

    public int? VisibilityMeters { get; }

    public int PressureHpa { get; }

    public SkyCondition Sky { get; }

    public static WeatherSnapshot Create(
        string cityName,
        string countryName,
        string countryCode,
        DateTimeOffset observedAtUtc,
        Temperature temperature,
        Temperature feelsLike,
        Temperature? dewPoint,
        RelativeHumidity humidity,
        Wind wind,
        int? visibilityMeters,
        int pressureHpa,
        SkyCondition sky)
    {
        if (string.IsNullOrWhiteSpace(cityName))
        {
            throw new DomainException("City name is required for a weather snapshot.");
        }

        if (string.IsNullOrWhiteSpace(countryName))
        {
            throw new DomainException("Country name is required for a weather snapshot.");
        }

        if (string.IsNullOrWhiteSpace(countryCode) || countryCode.Trim().Length != 2)
        {
            throw new DomainException("Country code must be a two-letter ISO 3166-1 alpha-2 code.");
        }

        if (pressureHpa <= 0)
        {
            throw new DomainException("Pressure must be positive.");
        }

        if (visibilityMeters is < 0)
        {
            throw new DomainException("Visibility cannot be negative.");
        }

        return new WeatherSnapshot(
            cityName.Trim(),
            countryName.Trim(),
            countryCode.Trim().ToUpperInvariant(),
            observedAtUtc.ToUniversalTime(),
            temperature,
            feelsLike,
            dewPoint,
            humidity,
            wind,
            visibilityMeters,
            pressureHpa,
            sky);
    }
}
