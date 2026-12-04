using Microsoft.EntityFrameworkCore;
using Xtramile.Application.Abstractions.Persistence;
using Xtramile.Domain.Notes;

namespace Xtramile.Infrastructure.Persistence.Repositories;

public sealed class WeatherNoteRepository(AppDbContext db) : IWeatherNoteRepository
{
    public async Task AddAsync(WeatherNote note, CancellationToken ct)
        => await db.WeatherNotes.AddAsync(note, ct);

    public Task<WeatherNote?> FindByIdAsync(Guid id, CancellationToken ct)
        => db.WeatherNotes
            .AsNoTracking()
            .FirstOrDefaultAsync(note => note.Id == id, ct);

    public async Task<IReadOnlyList<WeatherNote>> ListByCityAsync(int cityId, CancellationToken ct)
        => await db.WeatherNotes
            .AsNoTracking()
            .Where(note => note.CityId == cityId)
            .OrderByDescending(note => note.CreatedAtUtc)
            .ToListAsync(ct);
}
