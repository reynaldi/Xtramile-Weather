import { render, screen } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { describe, expect, it, vi } from 'vitest'
import { ApiError } from '../api/client'
import { NoteForm } from './NoteForm'

describe('NoteForm', () => {
  it('saves the trimmed note and confirms the result', async () => {
    const user = userEvent.setup()
    const save = vi.fn().mockResolvedValue({})

    render(<NoteForm cityName="Jakarta" countryName="Indonesia" save={save} />)

    await user.type(screen.getByLabelText('Weather note'), '  Great weather for a walk.  ')
    await user.click(screen.getByRole('button', { name: 'Save note' }))

    expect(save).toHaveBeenCalledWith('Great weather for a walk.')
    expect(await screen.findByText('Note saved.')).toBeInTheDocument()
    expect(screen.getByLabelText('Weather note')).toHaveValue('')
  })

  it('keeps submit disabled until there is non-whitespace content', async () => {
    const user = userEvent.setup()

    render(<NoteForm cityName="Jakarta" countryName="Indonesia" save={vi.fn()} />)

    const button = screen.getByRole('button', { name: 'Save note' })
    expect(button).toBeDisabled()

    await user.type(screen.getByLabelText('Weather note'), '   ')
    expect(button).toBeDisabled()

    await user.type(screen.getByLabelText('Weather note'), 'sunny')
    expect(button).toBeEnabled()
  })

  it('surfaces the API message when saving fails', async () => {
    const user = userEvent.setup()
    const save = vi.fn().mockRejectedValue(new ApiError(502, 'Bad Gateway'))

    render(<NoteForm cityName="Jakarta" countryName="Indonesia" save={save} />)

    await user.type(screen.getByLabelText('Weather note'), 'stormy')
    await user.click(screen.getByRole('button', { name: 'Save note' }))

    expect(await screen.findByRole('alert')).toHaveTextContent(/provider is unavailable/)
    expect(screen.getByLabelText('Weather note')).toHaveValue('stormy')
  })

  it('asks for a city before offering the form', () => {
    render(<NoteForm cityName="" countryName="" save={vi.fn()} />)

    expect(screen.getByText('Select a city to add a weather note.')).toBeInTheDocument()
    expect(screen.queryByRole('button', { name: 'Save note' })).not.toBeInTheDocument()
  })
})
