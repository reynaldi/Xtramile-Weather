using Xtramile.Domain.Weather;

namespace Xtramile.Tests.Domain;

[TestClass]
public sealed class WindTests
{
    [TestMethod]
    public void FromMph_ConvertsToKilometresPerHour()
    {
        var wind = Wind.FromMph(10d, 120);

        Assert.AreEqual(16.09344d, wind.SpeedKph, 0.001);
        Assert.AreEqual(120, wind.DirectionDegrees);
        Assert.AreEqual("ESE", wind.DirectionCompass);
    }

    [TestMethod]
    [DataRow(0, "N")]
    [DataRow(90, "E")]
    [DataRow(180, "S")]
    [DataRow(270, "W")]
    [DataRow(360, "N")]
    [DataRow(348, "NNW")]
    public void FromMph_MapsCompassPoints(int degrees, string expectedCompass)
    {
        var wind = Wind.FromMph(1d, degrees);

        Assert.AreEqual(expectedCompass, wind.DirectionCompass);
    }

    [TestMethod]
    public void FromMph_NullDirection_ReturnsNullDirection()
    {
        var wind = Wind.FromMph(5d, null);

        Assert.IsNull(wind.DirectionDegrees);
        Assert.IsNull(wind.DirectionCompass);
    }

    [TestMethod]
    public void FromMph_NegativeSpeed_Throws()
    {
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => Wind.FromMph(-1d, 0));
    }
}
