using MediatR;

namespace Xtramile.Application.Cities.Queries.GetCitiesByCountry;

public sealed record GetCitiesByCountryQuery(string CountryCode) : IRequest<IReadOnlyList<CityDto>>;
