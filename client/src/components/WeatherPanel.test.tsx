import { render, screen } from '@testing-library/react'
import { describe, expect, it, vi } from 'vitest'
import type { WeatherResponse } from '../types/api'
import { WeatherPanel } from './WeatherPanel'

const weather: WeatherResponse = {
  location: { city: 'Jakarta', country: 'Indonesia', countryCode: 'ID' },
  observedAtUtc: '2026-12-04T07:00:00+00:00',
  sky: { condition: 'Clear', description: 'clear sky', icon: '01d' },
  temperature: { celsius: 30, fahrenheit: 86 },
  feelsLike: { celsius: 33, fahrenheit: 91.4 },
  dewPoint: { celsius: 23.9, fahrenheit: 75 },
  humidityPercent: 70,
  wind: { speedKph: 13, directionDegrees: 120, directionCompass: 'ESE' },
  visibilityMeters: 10000,
  pressureHpa: 1008,
}

describe('WeatherPanel', () => {
  it('renders every required metric in both temperature units', () => {
    render(
      <WeatherPanel
        cityName="Jakarta"
        weather={weather}
        isLoading={false}
        isFetching={false}
        error={null}
        onRetry={vi.fn()}
      />,
    )

    expect(screen.getByLabelText('Current weather for Jakarta, Indonesia')).toHaveAttribute(
      'data-sky',
      'clear',
    )
    expect(screen.getByText('30.0')).toBeInTheDocument()
    expect(screen.getByText('86.0 °F')).toBeInTheDocument()
    expect(screen.getByText('33.0 °C / 91.4 °F')).toBeInTheDocument()
    expect(screen.getByText('23.9 °C / 75.0 °F')).toBeInTheDocument()
    expect(screen.getByText('70%')).toBeInTheDocument()
    expect(screen.getByText('13.0 km/h ESE')).toBeInTheDocument()
    expect(screen.getByText('10.0 km')).toBeInTheDocument()
    expect(screen.getByText('1008 hPa')).toBeInTheDocument()
  })

  it('shows a skeleton while the first reading is loading', () => {
    render(
      <WeatherPanel
        cityName="Jakarta"
        weather={undefined}
        isLoading
        isFetching
        error={null}
        onRetry={vi.fn()}
      />,
    )

    expect(screen.getByLabelText('Loading weather')).toBeInTheDocument()
  })

  it('asks for a city before rendering the panel', () => {
    render(
      <WeatherPanel
        cityName=""
        weather={undefined}
        isLoading={false}
        isFetching={false}
        error={null}
        onRetry={vi.fn()}
      />,
    )

    expect(screen.getByText('Select a country and city')).toBeInTheDocument()
  })
})
