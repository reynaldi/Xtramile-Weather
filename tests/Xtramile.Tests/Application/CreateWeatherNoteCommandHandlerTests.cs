using Microsoft.EntityFrameworkCore;
using Xtramile.Application.Common.Exceptions;
using Xtramile.Application.Weather.Notes.Commands.CreateWeatherNote;
using Xtramile.Domain.Common;
using Xtramile.Domain.Notes;
using Xtramile.Infrastructure.Persistence.Repositories;
using Xtramile.Tests.TestSupport;

namespace Xtramile.Tests.Application;

[TestClass]
public sealed class CreateWeatherNoteCommandHandlerTests
{
    private static readonly DateTimeOffset FixedNow =
        new(2026, 12, 4, 7, 0, 0, TimeSpan.Zero);

    [TestMethod]
    public async Task Handle_ValidCommand_PersistsNoteAndReturnsDto()
    {
        using var database = new SqliteTestDatabase();
        var handler = CreateHandler(database);

        var result = await handler.Handle(
            new CreateWeatherNoteCommand("ID", "Jakarta", "  a nice day  "),
            CancellationToken.None);

        Assert.AreNotEqual(Guid.Empty, result.Id);
        Assert.AreEqual("Jakarta", result.CityName);
        Assert.AreEqual("Indonesia", result.CountryName);
        Assert.AreEqual("a nice day", result.Content);
        Assert.AreEqual(FixedNow, result.CreatedAtUtc);

        var persisted = await database.Context.WeatherNotes
            .AsNoTracking()
            .SingleAsync(note => note.Id == result.Id);

        Assert.AreEqual(1, persisted.CityId);
        Assert.AreEqual("a nice day", persisted.Content);
        Assert.AreEqual(FixedNow.UtcDateTime, persisted.CreatedAtUtc);
    }

    [TestMethod]
    public async Task Handle_UnknownCity_ThrowsNotFound()
    {
        using var database = new SqliteTestDatabase();
        var handler = CreateHandler(database);

        await Assert.ThrowsExactlyAsync<NotFoundException>(
            () => handler.Handle(
                new CreateWeatherNoteCommand("ZZ", "Nowhere", "hello"),
                CancellationToken.None));

        Assert.AreEqual(0, await database.Context.WeatherNotes.CountAsync());
    }

    [TestMethod]
    public async Task Handle_ContentTooLong_ThrowsDomainRule()
    {
        using var database = new SqliteTestDatabase();
        var handler = CreateHandler(database);
        var content = new string('x', WeatherNote.MaxContentLength + 1);

        await Assert.ThrowsExactlyAsync<DomainException>(
            () => handler.Handle(
                new CreateWeatherNoteCommand("ID", "Jakarta", content),
                CancellationToken.None));
    }

    [TestMethod]
    public async Task Context_OrphanNote_ViolatesForeignKey()
    {
        using var database = new SqliteTestDatabase();
        var orphan = WeatherNote.Create(999, "orphan", FixedNow);
        database.Context.WeatherNotes.Add(orphan);

        await Assert.ThrowsExactlyAsync<DbUpdateException>(
            () => database.Context.SaveChangesAsync());
    }

    private static CreateWeatherNoteCommandHandler CreateHandler(SqliteTestDatabase database)
        => new(
            new CityRepository(database.Context),
            new WeatherNoteRepository(database.Context),
            database.Context,
            new TestTimeProvider(FixedNow));
}
