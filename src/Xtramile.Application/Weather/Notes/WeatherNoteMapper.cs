using Xtramile.Domain.Cities;
using Xtramile.Domain.Notes;

namespace Xtramile.Application.Weather.Notes;

internal static class WeatherNoteMapper
{
    public static WeatherNoteDto ToDto(WeatherNote note, City city)
        => new(
            note.Id,
            city.Name,
            city.CountryCode,
            city.Country.Name,
            note.Content,
            new DateTimeOffset(note.CreatedAtUtc, TimeSpan.Zero));
}
