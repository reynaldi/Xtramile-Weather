interface ErrorBannerProps {
  message: string
  onRetry?: () => void
}

export function ErrorBanner({ message, onRetry }: ErrorBannerProps) {
  return (
    <div className="error-banner" role="alert">
      <p className="error-banner__message">{message}</p>
      {onRetry ? (
        <button type="button" className="button button--ghost button--small" onClick={onRetry}>
          Retry
        </button>
      ) : null}
    </div>
  )
}
