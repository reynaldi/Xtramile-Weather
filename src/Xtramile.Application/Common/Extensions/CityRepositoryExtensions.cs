using Xtramile.Application.Abstractions.Persistence;
using Xtramile.Application.Common.Exceptions;
using Xtramile.Domain.Cities;

namespace Xtramile.Application.Common.Extensions;

public static class CityRepositoryExtensions
{
    public static async Task<City> GetRequiredAsync(
        this ICityRepository cities,
        string cityName,
        string? countryCode,
        CancellationToken ct)
    {
        var normalizedName = cityName.Trim();
        var normalizedCode = string.IsNullOrWhiteSpace(countryCode)
            ? null
            : countryCode.Trim().ToUpperInvariant();

        var matches = await cities.FindByNameAsync(normalizedName, normalizedCode, ct);

        return matches.Count switch
        {
            0 => throw new NotFoundException($"City '{normalizedName}' was not found."),
            > 1 => throw new AmbiguousCityException(
                $"City '{normalizedName}' matches more than one country. Specify the countryCode query parameter."),
            _ => matches[0]
        };
    }
}
