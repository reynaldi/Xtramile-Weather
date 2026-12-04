using NSubstitute;
using Xtramile.Application.Abstractions.Persistence;
using Xtramile.Application.Abstractions.Weather;
using Xtramile.Application.Common.Exceptions;
using Xtramile.Application.Weather.Queries.GetWeather;
using Xtramile.Domain.Cities;
using Xtramile.Domain.Countries;

namespace Xtramile.Tests.Application;

[TestClass]
public sealed class GetWeatherQueryHandlerTests
{
    private static readonly DateTimeOffset ObservedAt =
        new(2026, 12, 4, 7, 0, 0, TimeSpan.Zero);

    [TestMethod]
    public async Task Handle_ConvertsImperialReadingAndMapsRequiredFields()
    {
        var city = new City(1, "Jakarta", "ID", new Country("ID", "Indonesia"));
        var cities = Substitute.For<ICityRepository>();
        cities.FindByNameAsync("Jakarta", "ID", Arg.Any<CancellationToken>())
            .Returns(Task.FromResult<IReadOnlyList<City>>(new List<City> { city }));

        var weather = Substitute.For<IWeatherService>();
        weather.GetCurrentAsync("Jakarta", "ID", Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(new WeatherReading(
                TemperatureFahrenheit: 86d,
                FeelsLikeFahrenheit: 91.4d,
                HumidityPercent: 70,
                WindSpeedMph: 8.1d,
                WindDirectionDegrees: 120,
                VisibilityMeters: 10000,
                PressureHpa: 1008,
                Condition: "Clouds",
                Description: "scattered clouds",
                Icon: "03d",
                ObservedAtUtc: ObservedAt)));

        var handler = new GetWeatherQueryHandler(cities, weather);

        var result = await handler.Handle(new GetWeatherQuery("Jakarta", "ID"), CancellationToken.None);

        Assert.AreEqual("Jakarta", result.Location.City);
        Assert.AreEqual("Indonesia", result.Location.Country);
        Assert.AreEqual("ID", result.Location.CountryCode);
        Assert.AreEqual(30d, result.Temperature.Celsius, 0.05);
        Assert.AreEqual(86d, result.Temperature.Fahrenheit, 0.05);
        Assert.AreEqual(33d, result.FeelsLike.Celsius, 0.05);
        Assert.IsNotNull(result.DewPoint);
        Assert.AreEqual(23.93d, result.DewPoint.Celsius, 0.1);
        Assert.AreEqual(70, result.HumidityPercent);
        Assert.AreEqual(13d, result.Wind.SpeedKph, 0.05);
        Assert.AreEqual(120, result.Wind.DirectionDegrees);
        Assert.AreEqual("ESE", result.Wind.DirectionCompass);
        Assert.AreEqual(10000, result.VisibilityMeters);
        Assert.AreEqual(1008, result.PressureHpa);
        Assert.AreEqual("Clouds", result.Sky.Condition);
        Assert.AreEqual(ObservedAt, result.ObservedAtUtc);
        await weather.Received(1).GetCurrentAsync("Jakarta", "ID", Arg.Any<CancellationToken>());
    }

    [TestMethod]
    public async Task Handle_UnknownCity_ThrowsNotFound()
    {
        var cities = Substitute.For<ICityRepository>();
        cities.FindByNameAsync("Nowhere", null, Arg.Any<CancellationToken>())
            .Returns(Task.FromResult<IReadOnlyList<City>>(Array.Empty<City>()));

        var weather = Substitute.For<IWeatherService>();
        var handler = new GetWeatherQueryHandler(cities, weather);

        await Assert.ThrowsExactlyAsync<NotFoundException>(
            () => handler.Handle(new GetWeatherQuery("Nowhere", null), CancellationToken.None));

        await weather.DidNotReceive()
            .GetCurrentAsync(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<CancellationToken>());
    }

    [TestMethod]
    public async Task Handle_DuplicateCityNameWithoutCountry_ThrowsAmbiguous()
    {
        var cities = Substitute.For<ICityRepository>();
        cities.FindByNameAsync("Springfield", null, Arg.Any<CancellationToken>())
            .Returns(Task.FromResult<IReadOnlyList<City>>(new List<City>
            {
                new(1, "Springfield", "US"),
                new(2, "Springfield", "AU")
            }));

        var weather = Substitute.For<IWeatherService>();
        var handler = new GetWeatherQueryHandler(cities, weather);

        await Assert.ThrowsExactlyAsync<AmbiguousCityException>(
            () => handler.Handle(new GetWeatherQuery("Springfield", null), CancellationToken.None));
    }

    [TestMethod]
    public async Task Handle_InvalidProviderMetrics_ThrowsUpstreamFailure()
    {
        var city = new City(1, "Jakarta", "ID", new Country("ID", "Indonesia"));
        var cities = Substitute.For<ICityRepository>();
        cities.FindByNameAsync("Jakarta", "ID", Arg.Any<CancellationToken>())
            .Returns(Task.FromResult<IReadOnlyList<City>>(new List<City> { city }));

        var weather = Substitute.For<IWeatherService>();
        weather.GetCurrentAsync("Jakarta", "ID", Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(new WeatherReading(
                TemperatureFahrenheit: double.NaN,
                FeelsLikeFahrenheit: 91.4d,
                HumidityPercent: 70,
                WindSpeedMph: 8.1d,
                WindDirectionDegrees: 120,
                VisibilityMeters: 10000,
                PressureHpa: 1008,
                Condition: "Clouds",
                Description: "scattered clouds",
                Icon: "03d",
                ObservedAtUtc: ObservedAt)));

        var handler = new GetWeatherQueryHandler(cities, weather);

        await Assert.ThrowsExactlyAsync<UpstreamServiceException>(
            () => handler.Handle(new GetWeatherQuery("Jakarta", "ID"), CancellationToken.None));
    }
}
