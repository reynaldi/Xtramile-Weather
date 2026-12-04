using Xtramile.Domain.Cities;

namespace Xtramile.Application.Abstractions.Persistence;

public interface ICityRepository
{
    Task<IReadOnlyList<City>> FindByNameAsync(string cityName, string? countryCode, CancellationToken ct);

    Task<City?> FindByIdAsync(int id, CancellationToken ct);

    Task<IReadOnlyList<City>> ListByCountryAsync(string countryCode, CancellationToken ct);
}
