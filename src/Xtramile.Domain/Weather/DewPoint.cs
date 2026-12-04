namespace Xtramile.Domain.Weather;

public static class DewPoint
{
    private const double MagnusB = 17.62d;
    private const double MagnusC = 243.12d;

    public static Temperature? Calculate(Temperature temperature, RelativeHumidity humidity)
    {
        if (humidity.Percent == 0)
        {
            return null;
        }

        var gamma = Math.Log(humidity.Percent / 100d)
            + MagnusB * temperature.Celsius / (MagnusC + temperature.Celsius);
        var dewPointCelsius = MagnusC * gamma / (MagnusB - gamma);

        return Temperature.FromCelsius(dewPointCelsius);
    }
}
