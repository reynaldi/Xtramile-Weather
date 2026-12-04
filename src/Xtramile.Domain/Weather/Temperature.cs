namespace Xtramile.Domain.Weather;

public readonly record struct Temperature
{
    private const double AbsoluteZeroCelsius = -273.15d;
    private const double AbsoluteZeroFahrenheit = -459.67d;

    private Temperature(double celsius) => Celsius = celsius;

    public double Celsius { get; }

    public double Fahrenheit => Celsius * 9d / 5d + 32d;

    public static Temperature FromCelsius(double celsius)
    {
        GuardFinite(celsius, nameof(celsius));

        if (celsius < AbsoluteZeroCelsius)
        {
            throw new ArgumentOutOfRangeException(nameof(celsius), "Temperature cannot be below absolute zero.");
        }

        return new Temperature(celsius);
    }

    public static Temperature FromFahrenheit(double fahrenheit)
    {
        GuardFinite(fahrenheit, nameof(fahrenheit));

        if (fahrenheit < AbsoluteZeroFahrenheit)
        {
            throw new ArgumentOutOfRangeException(nameof(fahrenheit), "Temperature cannot be below absolute zero.");
        }

        return new Temperature((fahrenheit - 32d) * 5d / 9d);
    }

    private static void GuardFinite(double value, string parameterName)
    {
        if (double.IsNaN(value) || double.IsInfinity(value))
        {
            throw new ArgumentOutOfRangeException(parameterName, "Temperature must be a finite number.");
        }
    }
}
