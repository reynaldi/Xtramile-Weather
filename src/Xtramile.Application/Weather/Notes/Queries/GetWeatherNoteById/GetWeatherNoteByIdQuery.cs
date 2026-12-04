using MediatR;

namespace Xtramile.Application.Weather.Notes.Queries.GetWeatherNoteById;

public sealed record GetWeatherNoteByIdQuery(Guid Id) : IRequest<WeatherNoteDto>;
