import type { CityDto, CountryDto } from '../types/api'

interface CountryCityPickerProps {
  countries: CountryDto[]
  cities: CityDto[]
  countryCode: string
  cityName: string
  isLoadingCountries: boolean
  isLoadingCities: boolean
  citiesError: boolean
  onCountryChange: (countryCode: string) => void
  onCityChange: (cityName: string) => void
}

export function CountryCityPicker({
  countries,
  cities,
  countryCode,
  cityName,
  isLoadingCountries,
  isLoadingCities,
  citiesError,
  onCountryChange,
  onCityChange,
}: CountryCityPickerProps) {
  return (
    <div className="picker">
      <div className="field">
        <label className="field__label" htmlFor="country">
          Country
        </label>
        <select
          id="country"
          className="select"
          value={countryCode}
          onChange={(event) => onCountryChange(event.target.value)}
          disabled={isLoadingCountries}
        >
          <option value="">{isLoadingCountries ? 'Loading countries…' : 'Select a country'}</option>
          {countries.map((country) => (
            <option key={country.code} value={country.code}>
              {country.name}
            </option>
          ))}
        </select>
      </div>

      <div className="field">
        <label className="field__label" htmlFor="city">
          City
        </label>
        <select
          id="city"
          className="select"
          value={cityName}
          onChange={(event) => onCityChange(event.target.value)}
          disabled={!countryCode || isLoadingCities}
        >
          <option value="">
            {!countryCode
              ? 'Select a country first'
              : isLoadingCities
                ? 'Loading cities…'
                : 'Select a city'}
          </option>
          {cities.map((city) => (
            <option key={city.name} value={city.name}>
              {city.name}
            </option>
          ))}
        </select>
        {countryCode && !isLoadingCities && !citiesError && cities.length === 0 ? (
          <p className="field__hint">No cities found for this country.</p>
        ) : null}
      </div>
    </div>
  )
}
