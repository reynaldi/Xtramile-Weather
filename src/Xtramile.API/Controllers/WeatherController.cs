using MediatR;
using Microsoft.AspNetCore.Mvc;
using Xtramile.Application.Weather.Notes;
using Xtramile.Application.Weather.Notes.Commands.CreateWeatherNote;
using Xtramile.Application.Weather.Notes.Queries.GetWeatherNoteById;
using Xtramile.Application.Weather.Notes.Queries.GetWeatherNotes;
using Xtramile.Application.Weather.Queries.GetWeather;

namespace Xtramile.API.Controllers;

[ApiController]
[Route("api/weather")]
public sealed class WeatherController(IMediator mediator) : ControllerBase
{
    [HttpGet("{cityName}")]
    [ProducesResponseType<WeatherResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status502BadGateway)]
    public async Task<ActionResult<WeatherResponse>> GetWeather(
        string cityName,
        [FromQuery] string? countryCode,
        CancellationToken ct)
        => Ok(await mediator.Send(new GetWeatherQuery(cityName, countryCode), ct));

    [HttpPost("notes")]
    [ProducesResponseType<WeatherNoteDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<HttpValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<WeatherNoteDto>> CreateNote(
        [FromBody] CreateWeatherNoteCommand command,
        CancellationToken ct)
    {
        var note = await mediator.Send(command, ct);
        return CreatedAtAction(nameof(GetNote), new { id = note.Id }, note);
    }

    [HttpGet("notes/{id:guid}")]
    [ProducesResponseType<WeatherNoteDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<WeatherNoteDto>> GetNote(Guid id, CancellationToken ct)
        => Ok(await mediator.Send(new GetWeatherNoteByIdQuery(id), ct));

    [HttpGet("notes")]
    [ProducesResponseType<IReadOnlyList<WeatherNoteDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IReadOnlyList<WeatherNoteDto>>> GetNotes(
        [FromQuery] string cityName,
        [FromQuery] string? countryCode,
        CancellationToken ct)
        => Ok(await mediator.Send(new GetWeatherNotesQuery(cityName, countryCode), ct));
}
