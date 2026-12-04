using NSubstitute;
using Xtramile.Application.Abstractions.Persistence;
using Xtramile.Application.Common.Exceptions;
using Xtramile.Application.Weather.Notes.Queries.GetWeatherNoteById;
using Xtramile.Domain.Cities;
using Xtramile.Domain.Countries;
using Xtramile.Domain.Notes;

namespace Xtramile.Tests.Application;

[TestClass]
public sealed class GetWeatherNoteByIdQueryHandlerTests
{
    private static readonly City Jakarta =
        new(1, "Jakarta", "ID", new Country("ID", "Indonesia"));

    [TestMethod]
    public async Task Handle_ExistingNote_ReturnsDto()
    {
        var note = WeatherNote.Create(1, "hello", new DateTimeOffset(2026, 12, 4, 7, 0, 0, TimeSpan.Zero));

        var notes = Substitute.For<IWeatherNoteRepository>();
        notes.FindByIdAsync(note.Id, Arg.Any<CancellationToken>())
            .Returns(Task.FromResult<WeatherNote?>(note));

        var cities = Substitute.For<ICityRepository>();
        cities.FindByIdAsync(1, Arg.Any<CancellationToken>())
            .Returns(Task.FromResult<City?>(Jakarta));

        var handler = new GetWeatherNoteByIdQueryHandler(notes, cities);

        var result = await handler.Handle(new GetWeatherNoteByIdQuery(note.Id), CancellationToken.None);

        Assert.AreEqual(note.Id, result.Id);
        Assert.AreEqual("hello", result.Content);
        Assert.AreEqual("Jakarta", result.CityName);
        Assert.AreEqual("Indonesia", result.CountryName);
    }

    [TestMethod]
    public async Task Handle_UnknownNote_ThrowsNotFound()
    {
        var notes = Substitute.For<IWeatherNoteRepository>();
        notes.FindByIdAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromResult<WeatherNote?>(null));

        var cities = Substitute.For<ICityRepository>();
        var handler = new GetWeatherNoteByIdQueryHandler(notes, cities);

        await Assert.ThrowsExactlyAsync<NotFoundException>(
            () => handler.Handle(new GetWeatherNoteByIdQuery(Guid.NewGuid()), CancellationToken.None));

        await cities.DidNotReceive().FindByIdAsync(Arg.Any<int>(), Arg.Any<CancellationToken>());
    }

    [TestMethod]
    public async Task Handle_MissingCity_ThrowsNotFound()
    {
        var note = WeatherNote.Create(1, "hello", DateTimeOffset.UtcNow);

        var notes = Substitute.For<IWeatherNoteRepository>();
        notes.FindByIdAsync(note.Id, Arg.Any<CancellationToken>())
            .Returns(Task.FromResult<WeatherNote?>(note));

        var cities = Substitute.For<ICityRepository>();
        cities.FindByIdAsync(1, Arg.Any<CancellationToken>())
            .Returns(Task.FromResult<City?>(null));

        var handler = new GetWeatherNoteByIdQueryHandler(notes, cities);

        await Assert.ThrowsExactlyAsync<NotFoundException>(
            () => handler.Handle(new GetWeatherNoteByIdQuery(note.Id), CancellationToken.None));
    }
}
