using Xtramile.Domain.Notes;
using Xtramile.Infrastructure.Persistence.Repositories;
using Xtramile.Tests.TestSupport;

namespace Xtramile.Tests.Infrastructure;

[TestClass]
public sealed class WeatherNoteRepositoryTests
{
    private static readonly DateTimeOffset Now =
        new(2026, 12, 4, 7, 0, 0, TimeSpan.Zero);

    [TestMethod]
    public async Task ListByCityAsync_ReturnsNewestFirst()
    {
        using var database = new SqliteTestDatabase();
        database.Context.WeatherNotes.AddRange(
            WeatherNote.Create(1, "older", Now.AddHours(-1)),
            WeatherNote.Create(1, "newer", Now));
        await database.Context.SaveChangesAsync();

        var repository = new WeatherNoteRepository(database.Context);

        var notes = await repository.ListByCityAsync(1, CancellationToken.None);

        Assert.AreEqual(2, notes.Count);
        Assert.AreEqual("newer", notes[0].Content);
        Assert.AreEqual("older", notes[1].Content);
    }
}
