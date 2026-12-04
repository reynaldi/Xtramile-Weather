using Xtramile.Domain.Countries;

namespace Xtramile.Application.Abstractions.Persistence;

public interface ICountryRepository
{
    Task<IReadOnlyList<Country>> ListAsync(CancellationToken ct);

    Task<Country?> FindByCodeAsync(string countryCode, CancellationToken ct);
}
