using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Xtramile.Application.Cities.Queries.GetCitiesByCountry;
using Xtramile.Application.Common.Exceptions;
using Xtramile.Application.Countries.Queries.GetCountries;
using Xtramile.Application.Weather.Notes;
using Xtramile.Application.Weather.Notes.Commands.CreateWeatherNote;
using Xtramile.Application.Weather.Queries.GetWeather;
using Xtramile.Tests.TestSupport;

namespace Xtramile.Tests.API;

[TestClass]
public sealed class ApiEndpointTests
{
    private ApiFactory _factory = null!;
    private HttpClient _client = null!;

    [TestInitialize]
    public void SetUp()
    {
        _factory = new ApiFactory();
        _client = _factory.CreateClient();
    }

    [TestCleanup]
    public void TearDown()
    {
        _client.Dispose();
        _factory.Dispose();
    }

    [TestMethod]
    public async Task GetCountries_ReturnsSeededCatalog()
    {
        var response = await _client.GetAsync("/api/countries");

        Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);

        var countries = await response.Content.ReadFromJsonAsync<List<CountryDto>>();

        Assert.IsNotNull(countries);
        Assert.AreEqual(16, countries.Count);
        Assert.IsTrue(countries.Any(country => country is { Code: "ID", Name: "Indonesia" }));
    }

    [TestMethod]
    public async Task GetCities_ReturnsCitiesForCountry()
    {
        var response = await _client.GetAsync("/api/countries/ID/cities");

        Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);

        var cities = await response.Content.ReadFromJsonAsync<List<CityDto>>();

        Assert.IsNotNull(cities);
        Assert.AreEqual(5, cities.Count);
        Assert.IsTrue(cities.Any(city => city.Name == "Jakarta"));
    }

    [TestMethod]
    public async Task GetCities_UnknownCountry_Returns404Problem()
    {
        var response = await _client.GetAsync("/api/countries/ZZ/cities");

        Assert.AreEqual(HttpStatusCode.NotFound, response.StatusCode);
        Assert.AreEqual(404, await ReadStatusAsync(response));
    }

    [TestMethod]
    public async Task GetWeather_ReturnsEveryRequiredFieldInBothUnits()
    {
        var response = await _client.GetAsync("/api/weather/Jakarta?countryCode=ID");

        Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);

        var weather = await response.Content.ReadFromJsonAsync<WeatherResponse>();

        Assert.IsNotNull(weather);
        Assert.AreEqual("Jakarta", weather.Location.City);
        Assert.AreEqual("Indonesia", weather.Location.Country);
        Assert.AreEqual("ID", weather.Location.CountryCode);
        Assert.AreEqual(new DateTimeOffset(2026, 12, 4, 7, 0, 0, TimeSpan.Zero), weather.ObservedAtUtc);
        Assert.AreEqual(30d, weather.Temperature.Celsius, 0.05);
        Assert.AreEqual(86d, weather.Temperature.Fahrenheit, 0.05);
        Assert.AreEqual(33d, weather.FeelsLike.Celsius, 0.05);
        Assert.IsNotNull(weather.DewPoint);
        Assert.AreEqual(23.93d, weather.DewPoint.Celsius, 0.1);
        Assert.AreEqual(70, weather.HumidityPercent);
        Assert.AreEqual(13d, weather.Wind.SpeedKph, 0.05);
        Assert.AreEqual(120, weather.Wind.DirectionDegrees);
        Assert.AreEqual("ESE", weather.Wind.DirectionCompass);
        Assert.AreEqual(10000, weather.VisibilityMeters);
        Assert.AreEqual(1008, weather.PressureHpa);
        Assert.AreEqual("Clouds", weather.Sky.Condition);
        Assert.AreEqual("scattered clouds", weather.Sky.Description);
        Assert.AreEqual("03d", weather.Sky.Icon);
    }

    [TestMethod]
    public async Task GetWeather_UnknownCity_Returns404Problem()
    {
        var response = await _client.GetAsync("/api/weather/Nowhere?countryCode=ID");

        Assert.AreEqual(HttpStatusCode.NotFound, response.StatusCode);
        Assert.AreEqual(404, await ReadStatusAsync(response));
    }

    [TestMethod]
    public async Task GetWeather_ProviderFailure_Returns502Problem()
    {
        _factory.WeatherService.ExceptionToThrow = new UpstreamServiceException("provider is down");

        var response = await _client.GetAsync("/api/weather/Jakarta?countryCode=ID");

        Assert.AreEqual(HttpStatusCode.BadGateway, response.StatusCode);
        Assert.AreEqual(502, await ReadStatusAsync(response));
    }

    [TestMethod]
    public async Task GetWeather_ProviderTimeout_Returns504Problem()
    {
        _factory.WeatherService.ExceptionToThrow = new TimeoutException("provider timed out");

        var response = await _client.GetAsync("/api/weather/Jakarta?countryCode=ID");

        Assert.AreEqual(HttpStatusCode.GatewayTimeout, response.StatusCode);
        Assert.AreEqual(504, await ReadStatusAsync(response));
    }

    [TestMethod]
    public async Task CreateNote_PersistsAndCanBeReadBack()
    {
        var response = await _client.PostAsJsonAsync(
            "/api/weather/notes",
            new CreateWeatherNoteCommand("ID", "Jakarta", "  Great weather  "));

        Assert.AreEqual(HttpStatusCode.Created, response.StatusCode);
        Assert.IsNotNull(response.Headers.Location);
        StringAssert.Contains(response.Headers.Location.ToString(), "/api/weather/notes/");

        var note = await response.Content.ReadFromJsonAsync<WeatherNoteDto>();

        Assert.IsNotNull(note);
        Assert.AreNotEqual(Guid.Empty, note.Id);
        Assert.AreEqual("Great weather", note.Content);
        Assert.AreEqual("Jakarta", note.CityName);
        Assert.AreEqual("ID", note.CountryCode);
        Assert.AreEqual("Indonesia", note.CountryName);

        var getResponse = await _client.GetAsync($"/api/weather/notes/{note.Id}");
        Assert.AreEqual(HttpStatusCode.OK, getResponse.StatusCode);
        var fetched = await getResponse.Content.ReadFromJsonAsync<WeatherNoteDto>();
        Assert.IsNotNull(fetched);
        Assert.AreEqual(note.Id, fetched.Id);

        var listResponse = await _client.GetAsync("/api/weather/notes?cityName=Jakarta&countryCode=ID");
        Assert.AreEqual(HttpStatusCode.OK, listResponse.StatusCode);
        var notes = await listResponse.Content.ReadFromJsonAsync<List<WeatherNoteDto>>();
        Assert.IsNotNull(notes);
        Assert.AreEqual(1, notes.Count);
        Assert.AreEqual(note.Id, notes[0].Id);
    }

    [TestMethod]
    public async Task CreateNote_EmptyContent_Returns400WithFieldErrors()
    {
        var response = await _client.PostAsJsonAsync(
            "/api/weather/notes",
            new CreateWeatherNoteCommand("ID", "Jakarta", ""));

        Assert.AreEqual(HttpStatusCode.BadRequest, response.StatusCode);

        using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.AreEqual(400, document.RootElement.GetProperty("status").GetInt32());
        Assert.IsTrue(document.RootElement.GetProperty("errors").TryGetProperty("Content", out _));
    }

    [TestMethod]
    public async Task CreateNote_UnknownCity_Returns404Problem()
    {
        var response = await _client.PostAsJsonAsync(
            "/api/weather/notes",
            new CreateWeatherNoteCommand("ID", "Nowhere", "hello"));

        Assert.AreEqual(HttpStatusCode.NotFound, response.StatusCode);
        Assert.AreEqual(404, await ReadStatusAsync(response));
    }

    [TestMethod]
    public async Task GetNote_UnknownId_Returns404Problem()
    {
        var response = await _client.GetAsync($"/api/weather/notes/{Guid.NewGuid()}");

        Assert.AreEqual(HttpStatusCode.NotFound, response.StatusCode);
        Assert.AreEqual(404, await ReadStatusAsync(response));
    }

    private static async Task<int> ReadStatusAsync(HttpResponseMessage response)
    {
        using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        return document.RootElement.GetProperty("status").GetInt32();
    }
}
