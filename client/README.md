# Xtramile Weather — web client

A lightweight React client for the Xtramile Weather API. Pick a country, pick a city, read the
current conditions, and save a note against that city.

## Stack

| Concern      | Choice                   | Why                                                             |
| ------------ | ------------------------ | --------------------------------------------------------------- |
| UI           | React 19 + TypeScript    | Typed DTOs, small component tree, no framework ceremony         |
| Build        | Vite 8                   | Dev server, proxy, production build, Vitest integration         |
| Server state | TanStack Query 5         | Cancellation, caching, and stale-response safety around `fetch` |
| Styling      | Hand-written CSS         | Design tokens + BEM; no Tailwind, no UI kit                     |
| Tests        | Vitest + Testing Library | Fast, offline, jsdom                                            |

TypeScript runs with `strict` and `noUncheckedIndexedAccess`.

## Run it

Prerequisites: Node.js 20.19+ and the API. Start the backend from the repository root:

```powershell
dotnet run --project src/Xtramile.API --launch-profile http
```

Then, in another terminal:

```powershell
cd client
npm install
npm run dev
```

Open <http://localhost:5173>. The dev server proxies `/api` to `http://localhost:5106`, so
development is same-origin and **the API needs no CORS policy**.

If the API is not on the default port, set `VITE_API_BASE_URL` (see below) or edit the proxy in
`vite.config.ts`.

## Scripts

| Script                 | Effect                                                               |
| ---------------------- | -------------------------------------------------------------------- |
| `npm run dev`          | Vite dev server with the `/api` proxy on port 5173                   |
| `npm run build`        | `tsc -b` type check, then a production build in `dist/`              |
| `npm run preview`      | Serve the production build locally                                   |
| `npm run lint`         | ESLint 10 flat config, typescript-eslint, react-hooks, react-refresh |
| `npm run format`       | Prettier write                                                       |
| `npm run format:check` | Prettier check, safe for CI                                          |
| `npm test`             | Vitest, single run                                                   |
| `npm run test:watch`   | Vitest in watch mode                                                 |

## Configuration

`VITE_API_BASE_URL` defaults to `/api`. To point the client at an API on another origin, create
`client/.env.local`:

```dotenv
VITE_API_BASE_URL=https://localhost:7161/api
```

That path is cross-origin, so the API would then need a CORS policy. The default proxy avoids it.

## What the client does

1. `GET /api/countries` fills the country dropdown.
2. Selecting a country calls `GET /api/countries/{countryCode}/cities` and fills the city dropdown.
3. Selecting a city calls `GET /api/weather/{cityName}?countryCode={countryCode}` and renders the
   reading, then `GET /api/weather/notes?cityName=…&countryCode=…` renders the city's notes.
4. The note form posts `{ countryCode, cityName, content }` to `POST /api/weather/notes`. On
   success the notes query is invalidated, so the list is re-read from the API rather than patched
   optimistically.

The selected country and city live in the query string (`?country=ID&city=Jakarta`), so reload,
back/forward, and shared links all restore the same view.

## Source layout

```
src/
  main.tsx              QueryClient + root render
  App.tsx               selection state, query orchestration, layout
  api/client.ts         typed fetch functions + ApiError (ProblemDetails aware)
  api/queries.ts        query keys, retry policy, useQuery/useMutation hooks
  types/api.ts          hand-written mirror of the Application DTOs
  hooks/useUrlSelection.ts  URL as the single source of selection
  hooks/useTheme.ts     light/dark, persisted in localStorage
  components/           presentational components
  lib/                  formatting, ProblemDetails → copy, sky mapping
  styles/               tokens, base, layout, one file per component
```

Rules:

- Components never call `fetch`; everything goes through `src/api/client.ts`.
- Components receive data and callbacks as props. `App` owns the selection.
- No business vocabulary leaks in: the backend's term is **WeatherNote**, so the UI says "note" —
  never "favorite", "log", or "comment" (see the root `GLOSSARY.md`).

## Design decisions

**Proxy instead of CORS.** Development traffic stays on `localhost:5173`; Vite forwards `/api` to
`:5106`. The backend keeps a single origin and no `Access-Control-*` headers.

**URL as state.** A small `useSyncExternalStore` hook reads `?country=&city=`; `replaceState` keeps
the URL current without polluting history. Stale URL values are dropped once the catalog loads.

**TanStack Query over hand-rolled hooks.** Query keys include the city and country, so a fast
country/city switch cannot render an older response under a newer selection. It also gives
cancellation, retries with a 4xx exception, and query invalidation after a write.

**Tokens + theme attribute.** `styles/tokens.css` is the only place colours, spacing, radii, and
type sizes are defined. The theme is `data-theme="light|dark"` on `<html>`; an inline script in
`index.html` applies the stored or system preference before first paint, so there is no flash.

**Sky-driven hero.** The hero band sets `data-sky` from the provider's short condition and swaps a
pair of gradient tokens. A 25 % `#020617` scrim keeps white text readable: measured ratios after
the scrim are 5.25:1 at worst (snow, mist) and 6.0–17.7:1 elsewhere, above WCAG AA for normal text.
Text never sits on an unmodified gradient, and page chrome stays neutral.

**No third-party requests.** System font stack, inline SVG weather icons, no icon package, no
web-font CDN. The only network traffic is the API.

**Both units.** The API returns Celsius and Fahrenheit; the UI shows both (`30.0 °C / 86.0 °F`),
so the conversion requirement is visible without a toggle.

**Accessibility.** Labelled selects and textarea, a skip link, visible `:focus-visible` rings,
44 px minimum hit targets, `role="alert"` for failures, `aria-live` for the save confirmation,
`aria-busy` during refetches, and `prefers-reduced-motion` support.

## Tests

```powershell
npm test
```

20 tests, all offline, no network:

- `lib/format.test.ts` — freezing, boiling, negative, negative-zero, rounding, wind compass,
  visibility conversion, humidity and pressure.
- `lib/errorMessage.test.ts` — ProblemDetails field errors, 400/404/502/504, unreachable API.
- `components/NoteForm.test.tsx` — trimming, disabled state, success copy, failure copy.
- `components/CountryCityPicker.test.tsx` — selection callbacks and the disabled city select.
- `components/WeatherPanel.test.tsx` — every required metric, both units, skeleton, empty state.

## Limits

- Notes are global; the backend has no users or auth.
- One page, no router; the query string is the only navigation state.
- The app does not cache weather offline.
