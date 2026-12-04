using MediatR;

namespace Xtramile.Application.Weather.Queries.GetWeather;

public sealed record GetWeatherQuery(string CityName, string? CountryCode) : IRequest<WeatherResponse>;
