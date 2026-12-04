using MediatR;
using Xtramile.Application.Abstractions.Persistence;
using Xtramile.Application.Common.Extensions;

namespace Xtramile.Application.Weather.Notes.Queries.GetWeatherNotes;

public sealed class GetWeatherNotesQueryHandler(
    ICityRepository cities,
    IWeatherNoteRepository notes)
    : IRequestHandler<GetWeatherNotesQuery, IReadOnlyList<WeatherNoteDto>>
{
    public async Task<IReadOnlyList<WeatherNoteDto>> Handle(GetWeatherNotesQuery request, CancellationToken ct)
    {
        var city = await cities.GetRequiredAsync(request.CityName, request.CountryCode, ct);
        var items = await notes.ListByCityAsync(city.Id, ct);

        return items
            .Select(note => WeatherNoteMapper.ToDto(note, city))
            .ToList();
    }
}
