import { createContext, useCallback, useContext, useEffect, useState } from 'react'
import { request } from '../services/api'
import { areas } from '../utils/format'
const AuthContext = createContext(null)
export const accountArea = user => Object.entries(areas).find(([role]) => user.roles.includes(role))?.[1]

export function AuthProvider({ children }) {
  const [session, setSession] = useState(null)
  const [reason, setReason] = useState('')
  const token = session?.accessToken
  useEffect(() => {
    if (!token) return
    const timer = setTimeout(() => { setReason('Your session expired. Sign in again.'); setSession(null) }, Math.max(0, Date.parse(session.expiresAt) - Date.now()))
    return () => clearTimeout(timer)
  }, [token, session?.expiresAt])
  const api = useCallback(async (path, options = {}) => {
    try { return await request(path, { ...options, token }) }
    catch (error) {
      if (error.status === 401) {
        setSession(current => current?.accessToken === token ? null : current)
        setReason('Your session is no longer valid. Sign in again.')
      }
      throw error
    }
  }, [token])
  async function signIn(email, password) {
    const result = await request('/api/auth/login', { method:'POST', body:{email,password} })
    const user = await request('/api/auth/me', {token:result.accessToken})
    setReason(''); setSession({...result,user})
    return accountArea(user)
  }
  async function signOut() {
    try { await api('/api/auth/logout', {method:'POST'}) } catch (error) { if (error.status !== 401) throw error }
    setReason(''); setSession(null)
  }
  function updateUser(user) { setSession(s => s && ({ ...s, user:{...s.user,...user} })) }
  return <AuthContext.Provider value={{session,reason,api,signIn,signOut,updateUser}}>{children}</AuthContext.Provider>
}
export const useAuth = () => useContext(AuthContext)
