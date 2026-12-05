import { describeApiError } from '../lib/errorMessage'
import { formatDecimal, formatObservedLocal, formatObservedUtc } from '../lib/format'
import { skyKey } from '../lib/sky'
import type { WeatherResponse } from '../types/api'
import { ErrorBanner } from './ErrorBanner'
import { MetricGrid } from './MetricGrid'
import { Skeleton } from './Skeleton'
import { SkyIcon } from './SkyIcon'

interface WeatherPanelProps {
  cityName: string
  weather: WeatherResponse | undefined
  isLoading: boolean
  isFetching: boolean
  error: unknown
  onRetry: () => void
}

function WeatherSkeleton() {
  return (
    <div className="card weather-skeleton" aria-label="Loading weather">
      <Skeleton variant="hero" />
      <div className="weather-skeleton__metrics">
        {['feels', 'dew', 'humidity', 'wind', 'visibility', 'pressure'].map((key) => (
          <Skeleton key={key} variant="metric" />
        ))}
      </div>
    </div>
  )
}

export function WeatherPanel({
  cityName,
  weather,
  isLoading,
  isFetching,
  error,
  onRetry,
}: WeatherPanelProps) {
  if (!cityName) {
    return (
      <div className="card empty">
        <SkyIcon condition="Clouds" size="lg" className="empty__icon" />
        <p className="empty__title">Select a country and city</p>
        <p className="empty__hint">
          Current conditions, wind, visibility, pressure, and humidity will appear here.
        </p>
      </div>
    )
  }

  if (isLoading) {
    return <WeatherSkeleton />
  }

  if (error !== null && error !== undefined) {
    return (
      <div className="card">
        <ErrorBanner message={describeApiError(error)} onRetry={onRetry} />
      </div>
    )
  }

  if (!weather) {
    return null
  }

  return (
    <article
      className="card weather"
      data-sky={skyKey(weather.sky.condition)}
      aria-busy={isFetching}
      aria-label={`Current weather for ${weather.location.city}, ${weather.location.country}`}
    >
      <div className="weather__hero">
        <div>
          <p className="weather__place">
            {weather.location.city}, {weather.location.country}
          </p>
          <p className="weather__temp">
            <span className="weather__celsius">{formatDecimal(weather.temperature.celsius)}</span>
            <span className="weather__unit">°C</span>
            <span className="weather__fahrenheit">
              {formatDecimal(weather.temperature.fahrenheit)} °F
            </span>
          </p>
          <p className="weather__sky">
            <SkyIcon condition={weather.sky.condition} />
            <span>{weather.sky.condition}</span>
            <span aria-hidden="true">·</span>
            <span>{weather.sky.description}</span>
          </p>
        </div>
        <SkyIcon condition={weather.sky.condition} size="lg" className="weather__hero-icon" />
      </div>

      <MetricGrid weather={weather} />

      <p className="weather__timestamp">
        Observed{' '}
        <time
          dateTime={weather.observedAtUtc}
          title={`${formatObservedUtc(weather.observedAtUtc)} UTC`}
        >
          {formatObservedLocal(weather.observedAtUtc)}
        </time>
        <span>· {formatObservedUtc(weather.observedAtUtc)} UTC</span>
      </p>
    </article>
  )
}
