import type {
  CityDto,
  CountryDto,
  CreateWeatherNoteBody,
  ProblemDetails,
  WeatherNoteDto,
  WeatherResponse,
} from '../types/api'

const API_BASE_URL = import.meta.env.VITE_API_BASE_URL ?? '/api'

/** An API call that failed, either on the wire (status 0) or with a ProblemDetails body. */
export class ApiError extends Error {
  readonly status: number
  readonly errors?: Record<string, string[]>

  constructor(status: number, message: string, errors?: Record<string, string[]>) {
    super(message)
    this.name = 'ApiError'
    this.status = status
    this.errors = errors
  }
}

async function readProblem(response: Response): Promise<ProblemDetails> {
  try {
    return (await response.json()) as ProblemDetails
  } catch {
    return {}
  }
}

async function request<T>(path: string, init?: RequestInit): Promise<T> {
  const headers = new Headers(init?.headers)
  headers.set('Accept', 'application/json')
  if (init?.body !== undefined) {
    headers.set('Content-Type', 'application/json')
  }

  let response: Response
  try {
    response = await fetch(`${API_BASE_URL}${path}`, { ...init, headers })
  } catch (error) {
    if (error instanceof DOMException && error.name === 'AbortError') {
      throw error
    }
    throw new ApiError(0, 'Cannot reach the API.')
  }

  if (!response.ok) {
    const problem = await readProblem(response)
    const message = problem.detail ?? problem.title ?? `The API responded with ${response.status}.`
    throw new ApiError(response.status, message, problem.errors)
  }

  if (response.status === 204) {
    return undefined as T
  }

  return (await response.json()) as T
}

export function getCountries(signal?: AbortSignal): Promise<CountryDto[]> {
  return request<CountryDto[]>('/countries', { signal })
}

export function getCities(countryCode: string, signal?: AbortSignal): Promise<CityDto[]> {
  return request<CityDto[]>(`/countries/${encodeURIComponent(countryCode)}/cities`, { signal })
}

export function getWeather(
  cityName: string,
  countryCode: string,
  signal?: AbortSignal,
): Promise<WeatherResponse> {
  const query = new URLSearchParams({ countryCode })
  return request<WeatherResponse>(`/weather/${encodeURIComponent(cityName)}?${query.toString()}`, {
    signal,
  })
}

export function getNotes(
  cityName: string,
  countryCode: string,
  signal?: AbortSignal,
): Promise<WeatherNoteDto[]> {
  const query = new URLSearchParams({ cityName, countryCode })
  return request<WeatherNoteDto[]>(`/weather/notes?${query.toString()}`, { signal })
}

export function createNote(
  body: CreateWeatherNoteBody,
  signal?: AbortSignal,
): Promise<WeatherNoteDto> {
  return request<WeatherNoteDto>('/weather/notes', {
    method: 'POST',
    body: JSON.stringify(body),
    signal,
  })
}
