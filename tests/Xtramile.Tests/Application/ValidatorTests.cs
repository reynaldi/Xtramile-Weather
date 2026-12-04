using Xtramile.Application.Cities.Queries.GetCitiesByCountry;
using Xtramile.Application.Weather.Notes.Commands.CreateWeatherNote;
using Xtramile.Application.Weather.Notes.Queries.GetWeatherNoteById;
using Xtramile.Application.Weather.Notes.Queries.GetWeatherNotes;
using Xtramile.Application.Weather.Queries.GetWeather;
using Xtramile.Domain.Notes;

namespace Xtramile.Tests.Application;

[TestClass]
public sealed class ValidatorTests
{
    [TestMethod]
    public void CreateNote_EmptyContent_IsInvalid()
    {
        var validator = new CreateWeatherNoteCommandValidator();

        var result = validator.Validate(new CreateWeatherNoteCommand("ID", "Jakarta", "  "));

        Assert.IsFalse(result.IsValid);
        Assert.IsTrue(result.Errors.Any(error => error.PropertyName == "Content"));
    }

    [TestMethod]
    public void CreateNote_MaximumContent_IsValid()
    {
        var validator = new CreateWeatherNoteCommandValidator();
        var content = new string('x', WeatherNote.MaxContentLength);

        var result = validator.Validate(new CreateWeatherNoteCommand("ID", "Jakarta", content));

        Assert.IsTrue(result.IsValid);
    }

    [TestMethod]
    public void CreateNote_ContentTooLong_IsInvalid()
    {
        var validator = new CreateWeatherNoteCommandValidator();
        var content = new string('x', WeatherNote.MaxContentLength + 1);

        var result = validator.Validate(new CreateWeatherNoteCommand("ID", "Jakarta", content));

        Assert.IsFalse(result.IsValid);
        Assert.IsTrue(result.Errors.Any(error => error.PropertyName == "Content"));
    }

    [TestMethod]
    [DataRow("I")]
    [DataRow("IDX")]
    [DataRow("")]
    public void CreateNote_InvalidCountryCode_IsInvalid(string countryCode)
    {
        var validator = new CreateWeatherNoteCommandValidator();

        var result = validator.Validate(new CreateWeatherNoteCommand(countryCode, "Jakarta", "hello"));

        Assert.IsFalse(result.IsValid);
        Assert.IsTrue(result.Errors.Any(error => error.PropertyName == "CountryCode"));
    }

    [TestMethod]
    public void Cities_InvalidCountryCode_IsInvalid()
    {
        var validator = new GetCitiesByCountryQueryValidator();

        var result = validator.Validate(new GetCitiesByCountryQuery("IND"));

        Assert.IsFalse(result.IsValid);
    }

    [TestMethod]
    public void Weather_EmptyCity_IsInvalid()
    {
        var validator = new GetWeatherQueryValidator();

        var result = validator.Validate(new GetWeatherQuery("", null));

        Assert.IsFalse(result.IsValid);
        Assert.IsTrue(result.Errors.Any(error => error.PropertyName == "CityName"));
    }

    [TestMethod]
    public void Weather_NullCountryCode_IsValid()
    {
        var validator = new GetWeatherQueryValidator();

        var result = validator.Validate(new GetWeatherQuery("Jakarta", null));

        Assert.IsTrue(result.IsValid);
    }

    [TestMethod]
    public void Weather_InvalidCountryCode_IsInvalid()
    {
        var validator = new GetWeatherQueryValidator();

        var result = validator.Validate(new GetWeatherQuery("Jakarta", "IDX"));

        Assert.IsFalse(result.IsValid);
    }

    [TestMethod]
    public void Notes_EmptyCity_IsInvalid()
    {
        var validator = new GetWeatherNotesQueryValidator();

        var result = validator.Validate(new GetWeatherNotesQuery("", null));

        Assert.IsFalse(result.IsValid);
    }

    [TestMethod]
    public void NoteById_EmptyGuid_IsInvalid()
    {
        var validator = new GetWeatherNoteByIdQueryValidator();

        var result = validator.Validate(new GetWeatherNoteByIdQuery(Guid.Empty));

        Assert.IsFalse(result.IsValid);
    }
}
