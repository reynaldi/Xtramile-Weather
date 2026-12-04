using Xtramile.Domain.Common;
using Xtramile.Domain.Notes;

namespace Xtramile.Tests.Domain;

[TestClass]
public sealed class WeatherNoteTests
{
    private static readonly DateTimeOffset CreatedAt =
        new(2026, 12, 4, 7, 0, 0, TimeSpan.Zero);

    [TestMethod]
    public void Create_TrimsContent_AndAssignsIdentity()
    {
        var note = WeatherNote.Create(1, "  a nice day  ", CreatedAt);

        Assert.AreNotEqual(Guid.Empty, note.Id);
        Assert.AreEqual(1, note.CityId);
        Assert.AreEqual("a nice day", note.Content);
        Assert.AreEqual(CreatedAt.UtcDateTime, note.CreatedAtUtc);
    }

    [TestMethod]
    public void Create_NormalizesCreatedAtToUtc()
    {
        var localTime = new DateTimeOffset(2026, 12, 4, 14, 0, 0, TimeSpan.FromHours(7));

        var note = WeatherNote.Create(1, "hello", localTime);

        Assert.AreEqual(DateTimeKind.Utc, note.CreatedAtUtc.Kind);
        Assert.AreEqual(new DateTime(2026, 12, 4, 7, 0, 0, DateTimeKind.Utc), note.CreatedAtUtc);
    }

    [TestMethod]
    public void Create_EmptyContent_Throws()
    {
        Assert.ThrowsExactly<DomainException>(() => WeatherNote.Create(1, "   ", CreatedAt));
    }

    [TestMethod]
    public void Create_ContentLongerThanMaximum_Throws()
    {
        var content = new string('x', WeatherNote.MaxContentLength + 1);

        Assert.ThrowsExactly<DomainException>(() => WeatherNote.Create(1, content, CreatedAt));
    }

    [TestMethod]
    public void Create_InvalidCityId_Throws()
    {
        Assert.ThrowsExactly<DomainException>(() => WeatherNote.Create(0, "hello", CreatedAt));
    }
}
