import { useEffect, useState } from 'react'
import { Navigate, useParams } from 'react-router-dom'
import { LogOut } from 'lucide-react'
import { accountArea, useAuth } from '../../context/AuthContext'
import { request } from '../../services/api'

export default function AccountPage() {
  const { area } = useParams()
  const { session, clear, signOut } = useAuth()
  const [approved, setApproved] = useState(null)
  const [error, setError] = useState('')
  const [busy, setBusy] = useState(false)
  const ownArea = session && accountArea(session.user)
  useEffect(() => {
    if (!session || ownArea !== area) return
    const controller = new AbortController()
    setApproved(null)
    setError('')
    request('/api/access/' + area, { token: session.accessToken, signal: controller.signal })
      .then(() => { if (!controller.signal.aborted) setApproved(area) })
      .catch(e => {
        if (controller.signal.aborted) return
        if (e.status === 401) clear()
        else setError(e.message)
      })
    return () => controller.abort()
  }, [area, session, ownArea, clear])

  if (!session) return <Navigate to="/login" replace />
  if (area !== ownArea) return <Navigate to={'/account/' + ownArea} replace />
  async function logout() {
    setBusy(true)
    try { await signOut() } catch (failure) { setError(failure.message) }
    finally { setBusy(false) }
  }
  return <section className="auth-card"><div className="card-heading"><h1>Your account</h1></div>
    {error && <p role="alert" className="error">{error}</p>}
    {approved === area ? <dl className="profile">
      <dt>Name</dt><dd>{session.user.displayName}</dd>
      <dt>Email address</dt><dd>{session.user.email}</dd>
      <dt>Account role</dt><dd>{session.user.roles.join(', ')}</dd>
    </dl> : !error && <p role="status">Checking account access…</p>}
    <button className="primary" type="button" disabled={busy} onClick={logout}>
      {busy ? 'Signing out…' : 'Sign out of all sessions'}<LogOut size={16} aria-hidden="true" /></button>
  </section>
}
