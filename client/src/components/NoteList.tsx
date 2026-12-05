import { describeApiError } from '../lib/errorMessage'
import { formatNoteTime } from '../lib/format'
import type { WeatherNoteDto } from '../types/api'
import { ErrorBanner } from './ErrorBanner'
import { Skeleton } from './Skeleton'

interface NoteListProps {
  cityName: string
  notes: WeatherNoteDto[] | undefined
  isLoading: boolean
  error: unknown
  onRetry: () => void
}

export function NoteList({ cityName, notes, isLoading, error, onRetry }: NoteListProps) {
  return (
    <section className="card notes" aria-labelledby="notes-title">
      <div className="notes__header">
        <h2 id="notes-title" className="section-title">
          Weather notes
        </h2>
        {notes && notes.length > 0 ? <span className="notes__count">{notes.length}</span> : null}
      </div>

      {!cityName ? (
        <p className="notes__empty">Select a city to see its notes.</p>
      ) : error !== null && error !== undefined ? (
        <ErrorBanner message={describeApiError(error)} onRetry={onRetry} />
      ) : isLoading ? (
        <div className="notes__list" aria-hidden="true">
          <Skeleton variant="note" />
          <Skeleton variant="note" />
        </div>
      ) : notes && notes.length > 0 ? (
        <ul className="notes__list">
          {notes.map((note) => (
            <li className="note" key={note.id}>
              <p className="note__content">{note.content}</p>
              <time className="note__time" dateTime={note.createdAtUtc}>
                {formatNoteTime(note.createdAtUtc)}
              </time>
            </li>
          ))}
        </ul>
      ) : (
        <p className="notes__empty">No notes for {cityName} yet.</p>
      )}
    </section>
  )
}
