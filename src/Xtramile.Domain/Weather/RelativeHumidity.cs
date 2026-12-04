namespace Xtramile.Domain.Weather;

public readonly record struct RelativeHumidity
{
    private RelativeHumidity(int percent) => Percent = percent;

    public int Percent { get; }

    public static RelativeHumidity FromPercent(int percent)
    {
        if (percent is < 0 or > 100)
        {
            throw new ArgumentOutOfRangeException(nameof(percent), "Relative humidity must be between 0 and 100 percent.");
        }

        return new RelativeHumidity(percent);
    }
}
