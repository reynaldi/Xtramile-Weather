/// <reference types="vite/client" />

interface ImportMetaEnv {
  /** Absolute or rooted API base URL. Defaults to `/api`, which the Vite dev server proxies. */
  readonly VITE_API_BASE_URL?: string
}

interface ImportMeta {
  readonly env: ImportMetaEnv
}
