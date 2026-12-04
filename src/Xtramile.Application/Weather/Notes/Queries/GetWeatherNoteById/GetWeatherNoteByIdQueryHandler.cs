using MediatR;
using Xtramile.Application.Abstractions.Persistence;
using Xtramile.Application.Common.Exceptions;

namespace Xtramile.Application.Weather.Notes.Queries.GetWeatherNoteById;

public sealed class GetWeatherNoteByIdQueryHandler(
    IWeatherNoteRepository notes,
    ICityRepository cities)
    : IRequestHandler<GetWeatherNoteByIdQuery, WeatherNoteDto>
{
    public async Task<WeatherNoteDto> Handle(GetWeatherNoteByIdQuery request, CancellationToken ct)
    {
        var note = await notes.FindByIdAsync(request.Id, ct)
            ?? throw new NotFoundException($"Weather note '{request.Id}' was not found.");

        var city = await cities.FindByIdAsync(note.CityId, ct)
            ?? throw new NotFoundException($"City '{note.CityId}' was not found.");

        return WeatherNoteMapper.ToDto(note, city);
    }
}
