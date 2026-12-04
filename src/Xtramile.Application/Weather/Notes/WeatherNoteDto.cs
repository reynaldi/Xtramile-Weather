namespace Xtramile.Application.Weather.Notes;

public sealed record WeatherNoteDto(
    Guid Id,
    string CityName,
    string CountryCode,
    string CountryName,
    string Content,
    DateTimeOffset CreatedAtUtc);
