using Microsoft.EntityFrameworkCore;
using Xtramile.Application.Abstractions.Persistence;
using Xtramile.Domain.Cities;

namespace Xtramile.Infrastructure.Persistence.Repositories;

public sealed class CityRepository(AppDbContext db) : ICityRepository
{
    public async Task<IReadOnlyList<City>> FindByNameAsync(
        string cityName,
        string? countryCode,
        CancellationToken ct)
    {
        var normalizedName = cityName.Trim().ToLowerInvariant();
        var query = db.Cities
            .AsNoTracking()
            .Include(city => city.Country)
            .Where(city => city.Name.ToLower() == normalizedName);

        if (!string.IsNullOrWhiteSpace(countryCode))
        {
            var normalizedCode = countryCode.Trim().ToUpperInvariant();
            query = query.Where(city => city.CountryCode == normalizedCode);
        }

        return await query
            .OrderBy(city => city.CountryCode)
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<City>> ListByCountryAsync(string countryCode, CancellationToken ct)
    {
        var normalizedCode = countryCode.Trim().ToUpperInvariant();

        return await db.Cities
            .AsNoTracking()
            .Where(city => city.CountryCode == normalizedCode)
            .OrderBy(city => city.Name)
            .ToListAsync(ct);
    }

    public Task<City?> FindByIdAsync(int id, CancellationToken ct)
        => db.Cities
            .AsNoTracking()
            .Include(city => city.Country)
            .FirstOrDefaultAsync(city => city.Id == id, ct);
}
