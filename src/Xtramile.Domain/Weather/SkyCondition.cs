namespace Xtramile.Domain.Weather;

public sealed record SkyCondition
{
    private SkyCondition(string condition, string description, string icon)
    {
        Condition = condition;
        Description = description;
        Icon = icon;
    }

    public string Condition { get; }

    public string Description { get; }

    public string Icon { get; }

    public static SkyCondition FromProvider(string? condition, string? description, string? icon)
        => new(
            string.IsNullOrWhiteSpace(condition) ? "Unknown" : condition.Trim(),
            string.IsNullOrWhiteSpace(description) ? "Unknown" : description.Trim(),
            icon?.Trim() ?? string.Empty);
}
