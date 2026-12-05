import { describe, expect, it } from 'vitest'
import { ApiError } from '../api/client'
import { describeApiError } from './errorMessage'

describe('describeApiError', () => {
  it('prefers the first validation message over the generic problem title', () => {
    const error = new ApiError(400, 'One or more validation errors occurred.', {
      Content: ['The note must not exceed 1000 characters.'],
    })

    expect(describeApiError(error)).toBe('The note must not exceed 1000 characters.')
  })

  it('explains a missing city as a catalog problem', () => {
    expect(describeApiError(new ApiError(404, 'Not Found'))).toBe(
      'That city is not in the catalog.',
    )
  })

  it('explains upstream failures', () => {
    expect(describeApiError(new ApiError(502, 'Bad Gateway'))).toMatch(/provider is unavailable/)
    expect(describeApiError(new ApiError(504, 'Gateway Timeout'))).toMatch(/provider timed out/)
  })

  it('points at the local API when the request never reached it', () => {
    expect(describeApiError(new ApiError(0, 'Cannot reach the API.'))).toMatch(/localhost:5106/)
    expect(describeApiError(new TypeError('Failed to fetch'))).toMatch(/localhost:5106/)
  })

  it('falls back to a stable message for unknown failures', () => {
    expect(describeApiError('nope')).toBe('Something went wrong. Try again.')
  })
})
