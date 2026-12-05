/**
 * Mirrors the DTOs in Xtramile.Application. Keep in sync with:
 * - Countries/Queries/GetCountries/CountryDto.cs
 * - Cities/Queries/GetCitiesByCountry/CityDto.cs
 * - Weather/Queries/GetWeather/WeatherResponse.cs
 * - Weather/Notes/WeatherNoteDto.cs
 */

export interface CountryDto {
  code: string
  name: string
}

export interface CityDto {
  name: string
}

export interface LocationDto {
  city: string
  country: string
  countryCode: string
}

export interface SkyDto {
  condition: string
  description: string
  icon: string
}

export interface TemperatureDto {
  celsius: number
  fahrenheit: number
}

export interface WindDto {
  speedKph: number
  directionDegrees: number | null
  directionCompass: string | null
}

export interface WeatherResponse {
  location: LocationDto
  observedAtUtc: string
  sky: SkyDto
  temperature: TemperatureDto
  feelsLike: TemperatureDto
  dewPoint: TemperatureDto | null
  humidityPercent: number
  wind: WindDto
  visibilityMeters: number | null
  pressureHpa: number
}

export interface WeatherNoteDto {
  id: string
  cityName: string
  countryCode: string
  countryName: string
  content: string
  createdAtUtc: string
}

export interface CreateWeatherNoteBody {
  countryCode: string
  cityName: string
  content: string
}

/** RFC 9457 problem document returned by the API on failures. */
export interface ProblemDetails {
  type?: string
  title?: string
  status?: number
  detail?: string
  instance?: string
  errors?: Record<string, string[]>
}
