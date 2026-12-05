import { ApiError } from '../api/client'

/**
 * Turns an unknown failure into copy a person can act on. The backend answers
 * with RFC 9457 ProblemDetails, so field errors win over the generic title.
 */
export function describeApiError(error: unknown): string {
  if (error instanceof ApiError) {
    const fieldError = error.errors ? Object.values(error.errors).flat()[0] : undefined
    if (fieldError) {
      return fieldError
    }

    switch (error.status) {
      case 0:
        return 'Cannot reach the API. Is it running on http://localhost:5106?'
      case 400:
        return 'The request was rejected. Check the values and try again.'
      case 404:
        return 'That city is not in the catalog.'
      case 502:
        return 'The weather provider is unavailable. Try again in a moment.'
      case 504:
        return 'The weather provider timed out. Try again in a moment.'
      default:
        return error.message
    }
  }

  if (error instanceof TypeError) {
    return 'Cannot reach the API. Is it running on http://localhost:5106?'
  }

  if (error instanceof Error && error.message) {
    return error.message
  }

  return 'Something went wrong. Try again.'
}
