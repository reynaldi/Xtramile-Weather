using NSubstitute;
using Xtramile.Application.Abstractions.Persistence;
using Xtramile.Application.Common.Exceptions;
using Xtramile.Application.Weather.Notes.Queries.GetWeatherNotes;
using Xtramile.Domain.Cities;
using Xtramile.Domain.Countries;
using Xtramile.Domain.Notes;

namespace Xtramile.Tests.Application;

[TestClass]
public sealed class GetWeatherNotesQueryHandlerTests
{
    private static readonly City Jakarta =
        new(1, "Jakarta", "ID", new Country("ID", "Indonesia"));

    [TestMethod]
    public async Task Handle_ExistingCity_ReturnsNotes()
    {
        var cities = Substitute.For<ICityRepository>();
        cities.FindByNameAsync("Jakarta", "ID", Arg.Any<CancellationToken>())
            .Returns(Task.FromResult<IReadOnlyList<City>>(new List<City> { Jakarta }));

        var notes = Substitute.For<IWeatherNoteRepository>();
        notes.ListByCityAsync(1, Arg.Any<CancellationToken>())
            .Returns(Task.FromResult<IReadOnlyList<WeatherNote>>(new List<WeatherNote>
            {
                WeatherNote.Create(1, "first", new DateTimeOffset(2026, 12, 4, 6, 0, 0, TimeSpan.Zero)),
                WeatherNote.Create(1, "second", new DateTimeOffset(2026, 12, 4, 7, 0, 0, TimeSpan.Zero))
            }));

        var handler = new GetWeatherNotesQueryHandler(cities, notes);

        var result = await handler.Handle(new GetWeatherNotesQuery("Jakarta", "ID"), CancellationToken.None);

        Assert.AreEqual(2, result.Count);
        Assert.AreEqual("first", result[0].Content);
        Assert.AreEqual("second", result[1].Content);
        Assert.AreEqual("Indonesia", result[0].CountryName);
    }

    [TestMethod]
    public async Task Handle_UnknownCity_ThrowsNotFound()
    {
        var cities = Substitute.For<ICityRepository>();
        cities.FindByNameAsync("Nowhere", null, Arg.Any<CancellationToken>())
            .Returns(Task.FromResult<IReadOnlyList<City>>(Array.Empty<City>()));

        var notes = Substitute.For<IWeatherNoteRepository>();
        var handler = new GetWeatherNotesQueryHandler(cities, notes);

        await Assert.ThrowsExactlyAsync<NotFoundException>(
            () => handler.Handle(new GetWeatherNotesQuery("Nowhere", null), CancellationToken.None));

        await notes.DidNotReceive().ListByCityAsync(Arg.Any<int>(), Arg.Any<CancellationToken>());
    }
}
