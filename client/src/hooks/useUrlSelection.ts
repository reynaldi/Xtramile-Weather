import { useCallback, useSyncExternalStore } from 'react'

const SELECTION_EVENT = 'xtramile:selectionchange'

function subscribe(onChange: () => void) {
  window.addEventListener('popstate', onChange)
  window.addEventListener(SELECTION_EVENT, onChange)

  return () => {
    window.removeEventListener('popstate', onChange)
    window.removeEventListener(SELECTION_EVENT, onChange)
  }
}

function getSnapshot() {
  return window.location.search
}

function getServerSnapshot() {
  return ''
}

function replaceSearch(params: URLSearchParams) {
  const query = params.toString()
  window.history.replaceState(null, '', `${window.location.pathname}${query ? `?${query}` : ''}`)
  window.dispatchEvent(new Event(SELECTION_EVENT))
}

/**
 * The selected country and city live in the query string so a reload, a shared
 * link, and the back button all agree with the UI. No router required.
 */
export function useUrlSelection() {
  const search = useSyncExternalStore(subscribe, getSnapshot, getServerSnapshot)
  const params = new URLSearchParams(search)
  const countryCode = (params.get('country') ?? '').toUpperCase()
  const cityName = params.get('city') ?? ''

  const selectCountry = useCallback((code: string) => {
    const next = new URLSearchParams(window.location.search)
    if (code) {
      next.set('country', code)
    } else {
      next.delete('country')
    }
    next.delete('city')
    replaceSearch(next)
  }, [])

  const selectCity = useCallback((name: string) => {
    const next = new URLSearchParams(window.location.search)
    if (name) {
      next.set('city', name)
    } else {
      next.delete('city')
    }
    replaceSearch(next)
  }, [])

  return { countryCode, cityName, selectCountry, selectCity }
}
