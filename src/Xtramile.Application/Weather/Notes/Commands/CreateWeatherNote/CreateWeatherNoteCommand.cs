using MediatR;

namespace Xtramile.Application.Weather.Notes.Commands.CreateWeatherNote;

public sealed record CreateWeatherNoteCommand(string CountryCode, string CityName, string Content)
    : IRequest<WeatherNoteDto>;
