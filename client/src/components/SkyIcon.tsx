import type { ReactNode } from 'react'
import { skyKey, type SkyKey } from '../lib/sky'

const ICONS: Record<SkyKey, ReactNode> = {
  clear: (
    <>
      <circle cx="12" cy="12" r="4" />
      <path d="M12 2v2M12 20v2M4.93 4.93l1.41 1.41M17.66 17.66l1.41 1.41M2 12h2M20 12h2M4.93 19.07l1.41-1.41M17.66 6.34l1.41-1.41" />
    </>
  ),
  clouds: (
    <path d="M6.8 17.5a3.9 3.9 0 0 1-.5-7.77 5.4 5.4 0 0 1 10.4 1.07 4.15 4.15 0 0 1-.3 6.7H6.8Z" />
  ),
  rain: (
    <>
      <path d="M6.8 15.5a3.7 3.7 0 0 1-.5-7.37 5.1 5.1 0 0 1 9.83 1.01 3.95 3.95 0 0 1-.3 6.36H6.8Z" />
      <path d="M8.5 18.5 7.5 21M13 18.5 12 21M17.5 18.5 16.5 21" />
    </>
  ),
  snow: (
    <>
      <path d="M6.8 14.5a3.7 3.7 0 0 1-.5-7.37 5.1 5.1 0 0 1 9.83 1.01 3.95 3.95 0 0 1-.3 6.36H6.8Z" />
      <path d="M8.5 17.5v3M7.2 18.2l2.6 1.6M9.8 18.2l-2.6 1.6M15.5 17.5v3M14.2 18.2l2.6 1.6M16.8 18.2l-2.6 1.6" />
    </>
  ),
  storm: (
    <>
      <path d="M6.8 14.5a3.7 3.7 0 0 1-.5-7.37 5.1 5.1 0 0 1 9.83 1.01 3.95 3.95 0 0 1-.3 6.36H6.8Z" />
      <path d="M12.8 17.2 10.9 20.6h2.4l-1.5 3" />
    </>
  ),
  mist: <path d="M4 8h9M7 11h12M4 14h9M8 17h10M5 20h8" />,
  default: (
    <path d="M6.8 17.5a3.9 3.9 0 0 1-.5-7.77 5.4 5.4 0 0 1 10.4 1.07 4.15 4.15 0 0 1-.3 6.7H6.8Z" />
  ),
}

interface SkyIconProps {
  condition: string
  size?: 'sm' | 'lg'
  className?: string
}

export function SkyIcon({ condition, size = 'sm', className }: SkyIconProps) {
  const classes = ['sky-icon', `sky-icon--${size}`, className].filter(Boolean).join(' ')

  return (
    <svg
      className={classes}
      viewBox="0 0 24 24"
      fill="none"
      stroke="currentColor"
      strokeWidth={1.5}
      strokeLinecap="round"
      strokeLinejoin="round"
      aria-hidden="true"
      focusable="false"
    >
      {ICONS[skyKey(condition)]}
    </svg>
  )
}
