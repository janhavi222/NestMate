import { useState } from 'react'

/**
 * Custom hook for form state management with error handling.
 * Reduces boilerplate in pages that have add/edit forms.
 */
export function useForm(initialValues = {}) {
  const [values, setValues] = useState(initialValues)
  const [error, setError] = useState('')
  const [loading, setLoading] = useState(false)

  const handleChange = (field) => (e) => {
    setValues(prev => ({ ...prev, [field]: e.target.value }))
  }

  const setValue = (field, value) => {
    setValues(prev => ({ ...prev, [field]: value }))
  }

  const reset = () => {
    setValues(initialValues)
    setError('')
  }

  const handleSubmit = (onSubmit) => async (e) => {
    e.preventDefault()
    setError('')
    setLoading(true)
    try {
      await onSubmit(values)
      reset()
    } catch (err) {
      setError(err.message)
    } finally {
      setLoading(false)
    }
  }

  return { values, setValues, error, setError, loading, handleChange, setValue, reset, handleSubmit }
}
