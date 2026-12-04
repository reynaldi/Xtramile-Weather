using MediatR;
using Xtramile.Application.Abstractions.Persistence;

namespace Xtramile.Application.Countries.Queries.GetCountries;

public sealed class GetCountriesQueryHandler(ICountryRepository countries)
    : IRequestHandler<GetCountriesQuery, IReadOnlyList<CountryDto>>
{
    public async Task<IReadOnlyList<CountryDto>> Handle(GetCountriesQuery request, CancellationToken ct)
    {
        var items = await countries.ListAsync(ct);

        return items
            .Select(country => new CountryDto(country.Code, country.Name))
            .ToList();
    }
}
