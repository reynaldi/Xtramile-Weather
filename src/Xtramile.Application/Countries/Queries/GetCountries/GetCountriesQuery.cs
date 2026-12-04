using MediatR;

namespace Xtramile.Application.Countries.Queries.GetCountries;

public sealed record GetCountriesQuery : IRequest<IReadOnlyList<CountryDto>>;
