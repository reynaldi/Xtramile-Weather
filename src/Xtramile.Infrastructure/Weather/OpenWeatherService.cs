using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Options;
using Xtramile.Application.Abstractions.Weather;
using Xtramile.Application.Common.Exceptions;

namespace Xtramile.Infrastructure.Weather;

public sealed class OpenWeatherService(HttpClient httpClient, IOptions<OpenWeatherOptions> options)
    : IWeatherService
{
    public async Task<WeatherReading> GetCurrentAsync(
        string cityName,
        string countryCode,
        CancellationToken ct)
    {
        var apiKey = options.Value.ApiKey;
        if (string.IsNullOrWhiteSpace(apiKey))
        {
            throw new UpstreamServiceException("OpenWeather API key is not configured.");
        }

        var location = Uri.EscapeDataString($"{cityName},{countryCode}");
        var requestUri =
            $"data/2.5/weather?q={location}&units=imperial&appid={Uri.EscapeDataString(apiKey)}";

        try
        {
            using var response = await httpClient.GetAsync(requestUri, ct);

            if (!response.IsSuccessStatusCode)
            {
                throw new UpstreamServiceException(
                    $"OpenWeather returned HTTP {(int)response.StatusCode}.");
            }

            var payload = await response.Content.ReadFromJsonAsync<OpenWeatherCurrentWeather>(ct)
                ?? throw new UpstreamServiceException("OpenWeather returned an empty payload.");

            return payload.ToReading();
        }
        catch (TaskCanceledException ex) when (!ct.IsCancellationRequested)
        {
            throw new TimeoutException("The OpenWeather request timed out.", ex);
        }
        catch (HttpRequestException ex)
        {
            throw new UpstreamServiceException("The OpenWeather request failed.", ex);
        }
        catch (JsonException ex)
        {
            throw new UpstreamServiceException("OpenWeather returned a malformed payload.", ex);
        }
    }

    private sealed class OpenWeatherCurrentWeather
    {
        [JsonPropertyName("dt")]
        public long Dt { get; init; }

        [JsonPropertyName("main")]
        public OpenWeatherMain? Main { get; init; }

        [JsonPropertyName("wind")]
        public OpenWeatherWind? Wind { get; init; }

        [JsonPropertyName("visibility")]
        public int? Visibility { get; init; }

        [JsonPropertyName("weather")]
        public List<OpenWeatherCondition>? Weather { get; init; }

        public WeatherReading ToReading()
        {
            if (Dt <= 0
                || Main?.Temp is not { } temperature
                || Main.FeelsLike is not { } feelsLike
                || Main.Humidity is not { } humidity
                || Main.Pressure is not { } pressure
                || Wind?.Speed is not { } windSpeed
                || Weather is not { Count: > 0 })
            {
                throw new UpstreamServiceException("OpenWeather payload is missing required fields.");
            }

            var condition = Weather[0];

            return new WeatherReading(
                temperature,
                feelsLike,
                humidity,
                windSpeed,
                Wind.Deg,
                Visibility,
                pressure,
                condition.Main ?? "Unknown",
                condition.Description ?? "Unknown",
                condition.Icon ?? string.Empty,
                DateTimeOffset.FromUnixTimeSeconds(Dt));
        }
    }

    private sealed class OpenWeatherMain
    {
        [JsonPropertyName("temp")]
        public double? Temp { get; init; }

        [JsonPropertyName("feels_like")]
        public double? FeelsLike { get; init; }

        [JsonPropertyName("pressure")]
        public int? Pressure { get; init; }

        [JsonPropertyName("humidity")]
        public int? Humidity { get; init; }
    }

    private sealed class OpenWeatherWind
    {
        [JsonPropertyName("speed")]
        public double? Speed { get; init; }

        [JsonPropertyName("deg")]
        public int? Deg { get; init; }
    }

    private sealed class OpenWeatherCondition
    {
        [JsonPropertyName("main")]
        public string? Main { get; init; }

        [JsonPropertyName("description")]
        public string? Description { get; init; }

        [JsonPropertyName("icon")]
        public string? Icon { get; init; }
    }
}
