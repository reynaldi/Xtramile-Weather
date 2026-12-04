using Xtramile.Domain.Weather;

namespace Xtramile.Tests.Domain;

[TestClass]
public sealed class TemperatureTests
{
    [TestMethod]
    [DataRow(32d, 0d)]
    [DataRow(212d, 100d)]
    [DataRow(-40d, -40d)]
    [DataRow(98.6d, 37d)]
    [DataRow(-4d, -20d)]
    public void FromFahrenheit_ConvertsKnownPoints(double fahrenheit, double expectedCelsius)
    {
        var temperature = Temperature.FromFahrenheit(fahrenheit);

        Assert.AreEqual(expectedCelsius, temperature.Celsius, 0.0001);
    }

    [TestMethod]
    [DataRow(0d, 32d)]
    [DataRow(100d, 212d)]
    [DataRow(-40d, -40d)]
    public void FromCelsius_ExposesFahrenheit(double celsius, double expectedFahrenheit)
    {
        var temperature = Temperature.FromCelsius(celsius);

        Assert.AreEqual(expectedFahrenheit, temperature.Fahrenheit, 0.0001);
    }

    [TestMethod]
    public void FromFahrenheit_BelowAbsoluteZero_Throws()
    {
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(
            () => _ = Temperature.FromFahrenheit(-500d));
    }

    [TestMethod]
    public void FromFahrenheit_NaN_Throws()
    {
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(
            () => _ = Temperature.FromFahrenheit(double.NaN));
    }
}
