import { useId, useState, type FormEvent } from 'react'
import { describeApiError } from '../lib/errorMessage'

const MAX_LENGTH = 1000

interface NoteFormProps {
  cityName: string
  countryName: string
  /** Persists the note; rejects with an ApiError when the API refuses it. */
  save: (content: string) => Promise<unknown>
}

export function NoteForm({ cityName, countryName, save }: NoteFormProps) {
  const fieldId = useId()
  const [content, setContent] = useState('')
  const [state, setState] = useState<'idle' | 'saving' | 'saved'>('idle')
  const [error, setError] = useState<string | null>(null)

  const trimmed = content.trim()
  const canSubmit = cityName.length > 0 && trimmed.length > 0 && state !== 'saving'

  async function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    if (!canSubmit) {
      return
    }

    setState('saving')
    setError(null)

    try {
      await save(trimmed)
      setContent('')
      setState('saved')
    } catch (caught) {
      setError(describeApiError(caught))
      setState('idle')
    }
  }

  if (!cityName) {
    return <p className="note-form__hint">Select a city to add a weather note.</p>
  }

  return (
    <form className="note-form" onSubmit={handleSubmit} noValidate>
      <div>
        <h3 className="note-form__heading">Add a note</h3>
        <p className="note-form__hint">
          Saved for {cityName}
          {countryName ? `, ${countryName}` : ''}.
        </p>
      </div>

      <label className="visually-hidden" htmlFor={fieldId}>
        Weather note
      </label>
      <textarea
        id={fieldId}
        className="textarea"
        value={content}
        maxLength={MAX_LENGTH}
        placeholder="How does it feel outside?"
        aria-describedby={`${fieldId}-meta`}
        onChange={(event) => {
          setContent(event.target.value)
          setState('idle')
          setError(null)
        }}
      />

      <div className="note-form__meta" id={`${fieldId}-meta`}>
        <span>Trimmed before saving.</span>
        <span>
          {trimmed.length}/{MAX_LENGTH}
        </span>
      </div>

      {error ? (
        <p className="note-form__error" role="alert">
          {error}
        </p>
      ) : null}

      <div className="note-form__actions">
        <button className="button" type="submit" disabled={!canSubmit}>
          {state === 'saving' ? 'Saving…' : 'Save note'}
        </button>
        <span className="note-form__status" role="status" aria-live="polite">
          {state === 'saved' ? 'Note saved.' : ''}
        </span>
      </div>
    </form>
  )
}
