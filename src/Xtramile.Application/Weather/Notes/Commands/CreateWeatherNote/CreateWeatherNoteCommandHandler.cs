using MediatR;
using Xtramile.Application.Abstractions.Persistence;
using Xtramile.Application.Common.Extensions;
using Xtramile.Domain.Notes;

namespace Xtramile.Application.Weather.Notes.Commands.CreateWeatherNote;

public sealed class CreateWeatherNoteCommandHandler(
    ICityRepository cities,
    IWeatherNoteRepository notes,
    IUnitOfWork unitOfWork,
    TimeProvider timeProvider)
    : IRequestHandler<CreateWeatherNoteCommand, WeatherNoteDto>
{
    public async Task<WeatherNoteDto> Handle(CreateWeatherNoteCommand request, CancellationToken ct)
    {
        var city = await cities.GetRequiredAsync(request.CityName, request.CountryCode, ct);
        var note = WeatherNote.Create(city.Id, request.Content, timeProvider.GetUtcNow());

        await notes.AddAsync(note, ct);
        await unitOfWork.SaveChangesAsync(ct);

        return WeatherNoteMapper.ToDto(note, city);
    }
}
