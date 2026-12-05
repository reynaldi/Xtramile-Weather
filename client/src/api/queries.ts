import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { ApiError, createNote, getCities, getCountries, getNotes, getWeather } from './client'

export const queryKeys = {
  countries: ['countries'] as const,
  cities: (countryCode: string) => ['cities', countryCode] as const,
  weather: (cityName: string, countryCode: string) => ['weather', cityName, countryCode] as const,
  notes: (cityName: string, countryCode: string) => ['notes', cityName, countryCode] as const,
}

/** Retry once on transient failures; never retry a 4xx, which is a real answer. */
function retry(failureCount: number, error: Error): boolean {
  if (error instanceof ApiError && error.status >= 400 && error.status < 500) {
    return false
  }
  return failureCount < 1
}

export function useCountries() {
  return useQuery({
    queryKey: queryKeys.countries,
    queryFn: ({ signal }) => getCountries(signal),
    retry,
  })
}

export function useCities(countryCode: string) {
  return useQuery({
    queryKey: queryKeys.cities(countryCode),
    queryFn: ({ signal }) => getCities(countryCode, signal),
    enabled: countryCode.length === 2,
    retry,
  })
}

export function useWeather(cityName: string, countryCode: string) {
  return useQuery({
    queryKey: queryKeys.weather(cityName, countryCode),
    queryFn: ({ signal }) => getWeather(cityName, countryCode, signal),
    enabled: cityName.length > 0 && countryCode.length === 2,
    retry,
  })
}

export function useNotes(cityName: string, countryCode: string) {
  return useQuery({
    queryKey: queryKeys.notes(cityName, countryCode),
    queryFn: ({ signal }) => getNotes(cityName, countryCode, signal),
    enabled: cityName.length > 0 && countryCode.length === 2,
    retry,
  })
}

export function useCreateNote(cityName: string, countryCode: string) {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: (content: string) => createNote({ cityName, countryCode, content }),
    // Re-read the persisted list instead of guessing what the server stored.
    onSuccess: () =>
      queryClient.invalidateQueries({ queryKey: queryKeys.notes(cityName, countryCode) }),
  })
}
