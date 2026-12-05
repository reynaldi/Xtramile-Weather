interface SkeletonProps {
  variant?: 'line' | 'hero' | 'metric' | 'note'
}

export function Skeleton({ variant = 'line' }: SkeletonProps) {
  return <span className={`skeleton skeleton--${variant}`} aria-hidden="true" />
}
