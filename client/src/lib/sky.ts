export type SkyKey = 'clear' | 'clouds' | 'rain' | 'snow' | 'storm' | 'mist' | 'default'

const SKY_BY_CONDITION: Record<string, SkyKey> = {
  clear: 'clear',
  clouds: 'clouds',
  rain: 'rain',
  drizzle: 'rain',
  snow: 'snow',
  thunderstorm: 'storm',
  squall: 'storm',
  tornado: 'storm',
  mist: 'mist',
  fog: 'mist',
  haze: 'mist',
  smoke: 'mist',
  dust: 'mist',
  sand: 'mist',
  ash: 'mist',
}

/** Maps the provider's short condition (OpenWeatherMap `weather[0].main`) to a visual key. */
export function skyKey(condition: string): SkyKey {
  return SKY_BY_CONDITION[condition.trim().toLowerCase()] ?? 'default'
}
