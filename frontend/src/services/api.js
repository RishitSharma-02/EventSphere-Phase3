const base = (import.meta.env?.VITE_API_BASE_URL || '').replace(/\/$/, '')

export class ApiError extends Error {
  constructor(status, message) { super(message); this.status = status }
}
export function query(path, values = {}) {
  const params = new URLSearchParams()
  for (const [key, value] of Object.entries(values)) {
    if (value !== null && value !== undefined && value !== '') params.set(key, String(value))
  }
  return params.size ? path + '?' + params : path
}
export async function request(path, { method = 'GET', body, token, signal, headers, file } = {}) {
  let response
  try {
    response = await fetch(base + path, {
      method, signal, credentials: 'omit', cache: 'no-store',
      headers: { ...(body && { 'Content-Type': 'application/json' }), ...(token && { Authorization: 'Bearer ' + token }), ...headers },
      body: body ? JSON.stringify(body) : undefined,
    })
  } catch (error) {
    if (error.name === 'AbortError') throw error
    throw new ApiError(0, 'Cannot reach EventSphere. Check your connection and try again.')
  }
  if (!response.ok) {
    const problem = await response.json().catch(() => ({}))
    const fields = Object.values(problem.errors || {}).flat().join(' ')
    throw new ApiError(response.status, fields || problem.detail || problem.title || 'The request failed. Please try again.')
  }
  if (file) return response.blob()
  if (response.status === 204 || response.status === 202) return null
  return response.json()
}
export function download(blob, name) {
  const url = URL.createObjectURL(blob)
  const link = Object.assign(document.createElement('a'), { href: url, download: name })
  link.click()
  setTimeout(() => URL.revokeObjectURL(url), 1000)
}
