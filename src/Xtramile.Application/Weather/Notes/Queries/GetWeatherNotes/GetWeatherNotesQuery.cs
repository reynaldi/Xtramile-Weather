using MediatR;

namespace Xtramile.Application.Weather.Notes.Queries.GetWeatherNotes;

public sealed record GetWeatherNotesQuery(string CityName, string? CountryCode)
    : IRequest<IReadOnlyList<WeatherNoteDto>>;
