namespace Xtramile.Domain.Weather;

public readonly record struct Wind
{
    private const double MilesPerHourToKilometresPerHour = 1.609344d;

    private static readonly string[] CompassPoints =
    [
        "N", "NNE", "NE", "ENE", "E", "ESE", "SE", "SSE",
        "S", "SSW", "SW", "WSW", "W", "WNW", "NW", "NNW"
    ];

    private Wind(double speedKph, int? directionDegrees, string? directionCompass)
    {
        SpeedKph = speedKph;
        DirectionDegrees = directionDegrees;
        DirectionCompass = directionCompass;
    }

    public double SpeedKph { get; }

    public int? DirectionDegrees { get; }

    public string? DirectionCompass { get; }

    public static Wind FromMph(double speedMph, int? directionDegrees)
    {
        if (double.IsNaN(speedMph) || double.IsInfinity(speedMph) || speedMph < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(speedMph), "Wind speed must be a non-negative finite number.");
        }

        int? normalizedDegrees = directionDegrees is null
            ? null
            : ((directionDegrees.Value % 360) + 360) % 360;

        return new Wind(
            speedMph * MilesPerHourToKilometresPerHour,
            normalizedDegrees,
            normalizedDegrees is null ? null : ToCompassPoint(normalizedDegrees.Value));
    }

    private static string ToCompassPoint(int degrees)
    {
        var index = (int)Math.Round(degrees / 22.5d, MidpointRounding.AwayFromZero) % CompassPoints.Length;
        return CompassPoints[index];
    }
}
