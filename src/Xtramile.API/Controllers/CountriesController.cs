using MediatR;
using Microsoft.AspNetCore.Mvc;
using Xtramile.Application.Cities.Queries.GetCitiesByCountry;
using Xtramile.Application.Countries.Queries.GetCountries;

namespace Xtramile.API.Controllers;

[ApiController]
[Route("api/countries")]
public sealed class CountriesController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<CountryDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<CountryDto>>> GetCountries(CancellationToken ct)
        => Ok(await mediator.Send(new GetCountriesQuery(), ct));

    [HttpGet("{countryCode}/cities")]
    [ProducesResponseType<IReadOnlyList<CityDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IReadOnlyList<CityDto>>> GetCities(
        string countryCode,
        CancellationToken ct)
        => Ok(await mediator.Send(new GetCitiesByCountryQuery(countryCode), ct));
}
