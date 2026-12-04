using Xtramile.Domain.Common;

namespace Xtramile.Domain.Countries;

public sealed class Country
{
    public string Code { get; private set; } = string.Empty;

    public string Name { get; private set; } = string.Empty;

    private Country()
    {
    }

    public Country(string code, string name)
    {
        if (string.IsNullOrWhiteSpace(code) || code.Trim().Length != 2)
        {
            throw new DomainException("Country code must be a two-letter ISO 3166-1 alpha-2 code.");
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("Country name is required.");
        }

        Code = code.Trim().ToUpperInvariant();
        Name = name.Trim();
    }
}
