using Xtramile.Domain.Common;
using Xtramile.Domain.Countries;

namespace Xtramile.Domain.Cities;

public sealed class City
{
    public int Id { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public string CountryCode { get; private set; } = string.Empty;

    public Country Country { get; private set; } = null!;

    private City()
    {
    }

    public City(int id, string name, string countryCode)
    {
        if (id <= 0)
        {
            throw new DomainException("City id must be positive.");
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("City name is required.");
        }

        if (string.IsNullOrWhiteSpace(countryCode) || countryCode.Trim().Length != 2)
        {
            throw new DomainException("City country code must be a two-letter ISO 3166-1 alpha-2 code.");
        }

        Id = id;
        Name = name.Trim();
        CountryCode = countryCode.Trim().ToUpperInvariant();
    }

    public City(int id, string name, string countryCode, Country country)
        : this(id, name, countryCode)
    {
        Country = country ?? throw new DomainException("City country is required.");
    }
}
