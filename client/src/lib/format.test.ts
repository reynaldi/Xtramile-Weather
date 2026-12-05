import { describe, expect, it } from 'vitest'
import {
  formatDecimal,
  formatHumidity,
  formatPressure,
  formatTemperature,
  formatVisibility,
  formatWind,
} from './format'

describe('formatTemperature', () => {
  it('renders both units at freezing and boiling', () => {
    expect(formatTemperature({ celsius: 0, fahrenheit: 32 })).toBe('0.0 °C / 32.0 °F')
    expect(formatTemperature({ celsius: 100, fahrenheit: 212 })).toBe('100.0 °C / 212.0 °F')
  })

  it('keeps negative values signed and rounds to one decimal', () => {
    expect(formatTemperature({ celsius: -40, fahrenheit: -40 })).toBe('-40.0 °C / -40.0 °F')
    expect(formatTemperature({ celsius: -12.34, fahrenheit: 9.8 })).toBe('-12.3 °C / 9.8 °F')
  })

  it('normalises negative zero to zero', () => {
    expect(formatDecimal(-0.04)).toBe('0.0')
    expect(formatDecimal(-1.25)).toBe('-1.3')
  })
})

describe('metric formatting', () => {
  it('shows the compass direction only when the provider supplies one', () => {
    expect(formatWind({ speedKph: 13, directionDegrees: 120, directionCompass: 'ESE' })).toBe(
      '13.0 km/h ESE',
    )
    expect(formatWind({ speedKph: 4.5, directionDegrees: null, directionCompass: null })).toBe(
      '4.5 km/h',
    )
  })

  it('converts visibility from metres to kilometres and marks it missing when absent', () => {
    expect(formatVisibility(10000)).toBe('10.0 km')
    expect(formatVisibility(500)).toBe('0.5 km')
    expect(formatVisibility(null)).toBe('—')
  })

  it('renders humidity and pressure without decimals', () => {
    expect(formatHumidity(70)).toBe('70%')
    expect(formatPressure(1008)).toBe('1008 hPa')
  })
})
