using MediatR;
using Xtramile.Application.Abstractions.Persistence;
using Xtramile.Application.Common.Exceptions;

namespace Xtramile.Application.Cities.Queries.GetCitiesByCountry;

public sealed class GetCitiesByCountryQueryHandler(
    ICountryRepository countries,
    ICityRepository cities)
    : IRequestHandler<GetCitiesByCountryQuery, IReadOnlyList<CityDto>>
{
    public async Task<IReadOnlyList<CityDto>> Handle(GetCitiesByCountryQuery request, CancellationToken ct)
    {
        var normalizedCode = request.CountryCode.Trim().ToUpperInvariant();
        var country = await countries.FindByCodeAsync(normalizedCode, ct)
            ?? throw new NotFoundException($"Country '{normalizedCode}' was not found.");

        var items = await cities.ListByCountryAsync(country.Code, ct);

        return items
            .Select(city => new CityDto(city.Name))
            .ToList();
    }
}
