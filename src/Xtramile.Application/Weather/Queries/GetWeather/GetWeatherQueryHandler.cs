using MediatR;
using Xtramile.Application.Abstractions.Persistence;
using Xtramile.Application.Abstractions.Weather;
using Xtramile.Application.Common.Exceptions;
using Xtramile.Application.Common.Extensions;
using Xtramile.Domain.Common;
using Xtramile.Domain.Weather;

namespace Xtramile.Application.Weather.Queries.GetWeather;

public sealed class GetWeatherQueryHandler(
    ICityRepository cities,
    IWeatherService weather)
    : IRequestHandler<GetWeatherQuery, WeatherResponse>
{
    public async Task<WeatherResponse> Handle(GetWeatherQuery request, CancellationToken ct)
    {
        var city = await cities.GetRequiredAsync(request.CityName, request.CountryCode, ct);
        var reading = await weather.GetCurrentAsync(city.Name, city.CountryCode, ct);

        try
        {
            var temperature = Temperature.FromFahrenheit(reading.TemperatureFahrenheit);
            var feelsLike = Temperature.FromFahrenheit(reading.FeelsLikeFahrenheit);
            var humidity = RelativeHumidity.FromPercent(reading.HumidityPercent);
            var dewPoint = DewPoint.Calculate(temperature, humidity);
            var wind = Wind.FromMph(reading.WindSpeedMph, reading.WindDirectionDegrees);
            var sky = SkyCondition.FromProvider(reading.Condition, reading.Description, reading.Icon);

            var snapshot = WeatherSnapshot.Create(
                city.Name,
                city.Country.Name,
                city.CountryCode,
                reading.ObservedAtUtc,
                temperature,
                feelsLike,
                dewPoint,
                humidity,
                wind,
                reading.VisibilityMeters,
                reading.PressureHpa,
                sky);

            return WeatherResponseMapper.ToResponse(snapshot);
        }
        catch (DomainException ex)
        {
            throw new UpstreamServiceException(
                "The weather provider returned metrics that violate domain rules.",
                ex);
        }
        catch (ArgumentException ex)
        {
            throw new UpstreamServiceException(
                "The weather provider returned invalid metrics.",
                ex);
        }
    }
}
