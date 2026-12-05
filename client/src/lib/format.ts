import type { TemperatureDto, WindDto } from '../types/api'

/** Rounds to one decimal and turns tiny negatives (and -0) into 0. */
export function formatDecimal(value: number): string {
  const normalized = Math.abs(value) < 0.05 ? 0 : value
  return normalized.toFixed(1)
}

export function formatTemperature(temperature: TemperatureDto): string {
  return `${formatDecimal(temperature.celsius)} °C / ${formatDecimal(temperature.fahrenheit)} °F`
}

export function formatHumidity(percent: number): string {
  return `${Math.round(percent)}%`
}

export function formatWind(wind: WindDto): string {
  const speed = `${formatDecimal(wind.speedKph)} km/h`
  return wind.directionCompass ? `${speed} ${wind.directionCompass}` : speed
}

export function formatVisibility(meters: number | null): string {
  return meters === null ? '—' : `${formatDecimal(meters / 1000)} km`
}

export function formatPressure(hpa: number): string {
  return `${Math.round(hpa)} hPa`
}

const observedFormatter = new Intl.DateTimeFormat(undefined, {
  year: 'numeric',
  month: 'short',
  day: 'numeric',
  hour: '2-digit',
  minute: '2-digit',
})

const utcTimeFormatter = new Intl.DateTimeFormat('en-GB', {
  timeZone: 'UTC',
  hour: '2-digit',
  minute: '2-digit',
  hour12: false,
})

const noteFormatter = new Intl.DateTimeFormat(undefined, {
  year: 'numeric',
  month: 'short',
  day: 'numeric',
  hour: '2-digit',
  minute: '2-digit',
})

/** Local wall-clock label for an ISO instant. */
export function formatObservedLocal(isoUtc: string): string {
  return observedFormatter.format(new Date(isoUtc))
}

/** UTC wall-clock label for an ISO instant, used alongside the local time. */
export function formatObservedUtc(isoUtc: string): string {
  return utcTimeFormatter.format(new Date(isoUtc))
}

export function formatNoteTime(isoUtc: string): string {
  return noteFormatter.format(new Date(isoUtc))
}
