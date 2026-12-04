using Xtramile.Domain.Notes;

namespace Xtramile.Application.Abstractions.Persistence;

public interface IWeatherNoteRepository
{
    Task AddAsync(WeatherNote note, CancellationToken ct);

    Task<WeatherNote?> FindByIdAsync(Guid id, CancellationToken ct);

    Task<IReadOnlyList<WeatherNote>> ListByCityAsync(int cityId, CancellationToken ct);
}
