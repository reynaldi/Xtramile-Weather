import { render, screen } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { describe, expect, it, vi } from 'vitest'
import { CountryCityPicker } from './CountryCityPicker'

const countries = [
  { code: 'ID', name: 'Indonesia' },
  { code: 'JP', name: 'Japan' },
]

const cities = [{ name: 'Jakarta' }, { name: 'Bandung' }]

describe('CountryCityPicker', () => {
  it('reports country and city selections', async () => {
    const user = userEvent.setup()
    const onCountryChange = vi.fn()
    const onCityChange = vi.fn()

    render(
      <CountryCityPicker
        countries={countries}
        cities={cities}
        countryCode="ID"
        cityName=""
        isLoadingCountries={false}
        isLoadingCities={false}
        citiesError={false}
        onCountryChange={onCountryChange}
        onCityChange={onCityChange}
      />,
    )

    await user.selectOptions(screen.getByLabelText('Country'), 'JP')
    expect(onCountryChange).toHaveBeenCalledWith('JP')

    await user.selectOptions(screen.getByLabelText('City'), 'Bandung')
    expect(onCityChange).toHaveBeenCalledWith('Bandung')
  })

  it('keeps the city select disabled until a country is chosen', () => {
    render(
      <CountryCityPicker
        countries={countries}
        cities={[]}
        countryCode=""
        cityName=""
        isLoadingCountries={false}
        isLoadingCities={false}
        citiesError={false}
        onCountryChange={vi.fn()}
        onCityChange={vi.fn()}
      />,
    )

    expect(screen.getByLabelText('City')).toBeDisabled()
    expect(screen.getByRole('option', { name: 'Select a country first' })).toBeInTheDocument()
  })
})
