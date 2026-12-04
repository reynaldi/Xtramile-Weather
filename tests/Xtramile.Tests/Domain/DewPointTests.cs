using Xtramile.Domain.Weather;

namespace Xtramile.Tests.Domain;

[TestClass]
public sealed class DewPointTests
{
    [TestMethod]
    public void Calculate_AtSaturation_ReturnsSameTemperature()
    {
        var dewPoint = DewPoint.Calculate(
            Temperature.FromCelsius(20d),
            RelativeHumidity.FromPercent(100));

        Assert.IsNotNull(dewPoint);
        Assert.AreEqual(20d, dewPoint.Value.Celsius, 0.05);
    }

    [TestMethod]
    public void Calculate_KnownValue_ReturnsExpectedTemperature()
    {
        var dewPoint = DewPoint.Calculate(
            Temperature.FromCelsius(30d),
            RelativeHumidity.FromPercent(50));

        Assert.IsNotNull(dewPoint);
        Assert.AreEqual(18.44d, dewPoint.Value.Celsius, 0.1);
    }

    [TestMethod]
    public void Calculate_NegativeTemperature_ReturnsExpectedTemperature()
    {
        var dewPoint = DewPoint.Calculate(
            Temperature.FromCelsius(-10d),
            RelativeHumidity.FromPercent(50));

        Assert.IsNotNull(dewPoint);
        Assert.AreEqual(-18.47d, dewPoint.Value.Celsius, 0.1);
    }

    [TestMethod]
    public void Calculate_ZeroHumidity_ReturnsNull()
    {
        var dewPoint = DewPoint.Calculate(
            Temperature.FromCelsius(30d),
            RelativeHumidity.FromPercent(0));

        Assert.IsNull(dewPoint);
    }
}
