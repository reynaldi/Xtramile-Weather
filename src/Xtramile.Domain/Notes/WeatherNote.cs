using Xtramile.Domain.Common;

namespace Xtramile.Domain.Notes;

public sealed class WeatherNote
{
    public const int MaxContentLength = 1000;

    public Guid Id { get; private set; }

    public int CityId { get; private set; }

    public string Content { get; private set; } = string.Empty;

    public DateTime CreatedAtUtc { get; private set; }

    private WeatherNote()
    {
    }

    public static WeatherNote Create(int cityId, string? content, DateTimeOffset createdAtUtc)
    {
        if (cityId <= 0)
        {
            throw new DomainException("A weather note must reference a city.");
        }

        var normalizedContent = content?.Trim() ?? string.Empty;
        if (normalizedContent.Length == 0)
        {
            throw new DomainException("Note content is required.");
        }

        if (normalizedContent.Length > MaxContentLength)
        {
            throw new DomainException($"Note content must be at most {MaxContentLength} characters.");
        }

        return new WeatherNote
        {
            Id = Guid.NewGuid(),
            CityId = cityId,
            Content = normalizedContent,
            CreatedAtUtc = createdAtUtc.UtcDateTime
        };
    }
}
