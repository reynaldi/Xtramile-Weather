import { useEffect } from 'react'
import { useCities, useCountries, useCreateNote, useNotes, useWeather } from './api/queries'
import { CountryCityPicker } from './components/CountryCityPicker'
import { ErrorBanner } from './components/ErrorBanner'
import { NoteForm } from './components/NoteForm'
import { NoteList } from './components/NoteList'
import { SkyIcon } from './components/SkyIcon'
import { ThemeToggle } from './components/ThemeToggle'
import { WeatherPanel } from './components/WeatherPanel'
import { useTheme } from './hooks/useTheme'
import { useUrlSelection } from './hooks/useUrlSelection'
import { describeApiError } from './lib/errorMessage'

export default function App() {
  const { theme, toggleTheme } = useTheme()
  const { countryCode, cityName, selectCountry, selectCity } = useUrlSelection()

  const countriesQuery = useCountries()
  const countries = countriesQuery.data ?? []
  const countryCodeIsValid = countries.some((country) => country.code === countryCode)
  const activeCountryCode = countryCode && countryCodeIsValid ? countryCode : ''

  const citiesQuery = useCities(activeCountryCode)
  const cities = citiesQuery.data ?? []
  const cityIsValid = cities.some((city) => city.name === cityName)
  const activeCityName = cityName && cityIsValid ? cityName : ''

  const activeCountry = countries.find((country) => country.code === activeCountryCode)

  const weatherQuery = useWeather(activeCityName, activeCountryCode)
  const notesQuery = useNotes(activeCityName, activeCountryCode)
  const createNote = useCreateNote(activeCityName, activeCountryCode)

  // A URL can name a country or city that is not in the catalog; drop the stale part.
  useEffect(() => {
    if (countryCode && countriesQuery.isSuccess && !countryCodeIsValid) {
      selectCountry('')
    }
  }, [countryCode, countriesQuery.isSuccess, countryCodeIsValid, selectCountry])

  useEffect(() => {
    if (!countryCode && cityName) {
      selectCity('')
    }
  }, [countryCode, cityName, selectCity])

  useEffect(() => {
    if (cityName && citiesQuery.isSuccess && !cityIsValid) {
      selectCity('')
    }
  }, [cityName, citiesQuery.isSuccess, cityIsValid, selectCity])

  return (
    <>
      <a className="skip-link" href="#main">
        Skip to content
      </a>

      <div className="app">
        <header className="topbar">
          <div className="topbar__brand">
            <SkyIcon condition="Clear" className="topbar__mark" />
            <div>
              <p className="topbar__title">Xtramile Weather</p>
              <p className="topbar__subtitle">Current conditions from the city catalog.</p>
            </div>
          </div>
          <ThemeToggle theme={theme} onToggle={toggleTheme} />
        </header>

        <main id="main" className="layout">
          <section className="card" aria-labelledby="controls-title">
            <h2 id="controls-title" className="section-title">
              Find a city
            </h2>

            {countriesQuery.isError ? (
              <ErrorBanner
                message={describeApiError(countriesQuery.error)}
                onRetry={() => countriesQuery.refetch()}
              />
            ) : (
              <CountryCityPicker
                countries={countries}
                cities={cities}
                countryCode={activeCountryCode}
                cityName={activeCityName}
                isLoadingCountries={countriesQuery.isLoading}
                isLoadingCities={citiesQuery.isLoading}
                citiesError={citiesQuery.isError}
                onCountryChange={selectCountry}
                onCityChange={selectCity}
              />
            )}

            {citiesQuery.isError ? (
              <ErrorBanner
                message={describeApiError(citiesQuery.error)}
                onRetry={() => citiesQuery.refetch()}
              />
            ) : null}

            <NoteForm
              cityName={activeCityName}
              countryName={activeCountry?.name ?? ''}
              save={createNote.mutateAsync}
            />
          </section>

          <div className="layout__results">
            <WeatherPanel
              cityName={activeCityName}
              weather={weatherQuery.data}
              isLoading={weatherQuery.isPending && weatherQuery.fetchStatus === 'fetching'}
              isFetching={weatherQuery.isFetching}
              error={weatherQuery.isError ? weatherQuery.error : null}
              onRetry={() => weatherQuery.refetch()}
            />

            <NoteList
              cityName={activeCityName}
              notes={notesQuery.data}
              isLoading={notesQuery.isPending && notesQuery.fetchStatus === 'fetching'}
              error={notesQuery.isError ? notesQuery.error : null}
              onRetry={() => notesQuery.refetch()}
            />
          </div>
        </main>

        <footer className="footer">
          <p>
            Weather data from OpenWeatherMap via the Xtramile API. Times are shown in your local
            timezone, with UTC alongside.
          </p>
        </footer>
      </div>
    </>
  )
}
