import {
  formatHumidity,
  formatPressure,
  formatTemperature,
  formatVisibility,
  formatWind,
} from '../lib/format'
import type { WeatherResponse } from '../types/api'

interface MetricGridProps {
  weather: WeatherResponse
}

export function MetricGrid({ weather }: MetricGridProps) {
  const metrics = [
    { label: 'Feels like', value: formatTemperature(weather.feelsLike) },
    {
      label: 'Dew point',
      value: weather.dewPoint ? formatTemperature(weather.dewPoint) : '—',
      hint: weather.dewPoint ? undefined : 'Not reported',
    },
    { label: 'Humidity', value: formatHumidity(weather.humidityPercent) },
    {
      label: 'Wind',
      value: formatWind(weather.wind),
      hint:
        weather.wind.directionDegrees === null
          ? undefined
          : `${Math.round(weather.wind.directionDegrees)}°`,
    },
    { label: 'Visibility', value: formatVisibility(weather.visibilityMeters) },
    { label: 'Pressure', value: formatPressure(weather.pressureHpa) },
  ]

  return (
    <dl className="metrics">
      {metrics.map((metric) => (
        <div className="metric" key={metric.label}>
          <dt className="metric__label">{metric.label}</dt>
          <dd className="metric__value">
            {metric.value}
            {metric.hint ? <span className="metric__hint">{metric.hint}</span> : null}
          </dd>
        </div>
      ))}
    </dl>
  )
}
