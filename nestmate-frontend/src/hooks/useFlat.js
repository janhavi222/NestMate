import { useState, useEffect } from 'react'
import { api } from '../services/api.js'

/**
 * Custom hook to load the current user's flat data.
 * Eliminates the repeated flat-loading pattern across pages.
 */
export function useFlat() {
  const [flat, setFlat] = useState(null)
  const [loading, setLoading] = useState(true)

  useEffect(() => {
    api.getMyFlat()
      .then(setFlat)
      .catch(() => setFlat(null))
      .finally(() => setLoading(false))
  }, [])

  return { flat, loading }
}
