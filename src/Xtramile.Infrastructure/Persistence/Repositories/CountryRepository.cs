using Microsoft.EntityFrameworkCore;
using Xtramile.Application.Abstractions.Persistence;
using Xtramile.Domain.Countries;

namespace Xtramile.Infrastructure.Persistence.Repositories;

public sealed class CountryRepository(AppDbContext db) : ICountryRepository
{
    public async Task<IReadOnlyList<Country>> ListAsync(CancellationToken ct)
        => await db.Countries
            .AsNoTracking()
            .OrderBy(country => country.Name)
            .ToListAsync(ct);

    public Task<Country?> FindByCodeAsync(string countryCode, CancellationToken ct)
    {
        var normalizedCode = countryCode.Trim().ToUpperInvariant();

        return db.Countries
            .AsNoTracking()
            .FirstOrDefaultAsync(country => country.Code == normalizedCode, ct);
    }
}
