import { useRef, useState } from 'react'
import { ArrowRight } from 'lucide-react'
import { Link, Navigate, useLocation, useNavigate } from 'react-router-dom'
import { accountArea, useAuth } from '../../context/AuthContext'
import { request } from '../../services/api'
import PasswordField from '../../components/PasswordField'

export default function AuthPage({ register = false }) {
  const { signIn, session, reason } = useAuth()
  const navigate = useNavigate()
  const location = useLocation()
  const [busy, setBusy] = useState(false)
  const [error, setError] = useState('')
  const pending = useRef(false)
  if (session) return <Navigate to={'/account/' + accountArea(session.user)} replace />

  async function submit(event) {
    event.preventDefault()
    if (pending.current) return
    pending.current = true
    setBusy(true)
    setError('')
    const values = new FormData(event.currentTarget)
    const email = values.get('email').trim()
    const password = values.get('password')
    try {
      if (register) {
        await request('/api/auth/register', { method: 'POST',
          body: { displayName: values.get('displayName').trim(), email, password } })
        navigate('/login', { replace: true, state: { created: true, email } })
      } else {
        const area = await signIn(email, password)
        navigate('/account/' + area, { replace: true })
      }
    } catch (failure) { setError(failure.message) }
    finally { pending.current = false; setBusy(false) }
  }

  return <section className="auth-card">
    <div className="card-heading">
      <h1>{register ? 'Create your account' : 'Sign in to EventSphere'}</h1>
      <p>{register ? 'Register for a participant account with XYZ Events.' : 'Enter the email and password for your account.'}</p>
    </div>
    {!register && location.state?.created && <p className="notice" role="status">Account created. Sign in to continue.</p>}
    {!register && reason && <p className="notice" role="status">{reason}</p>}
    {error && <p className="error" role="alert">{error}</p>}
    <form onSubmit={submit}>
      <fieldset disabled={busy}>
        {register && <div className="field"><label htmlFor="displayName">Full name</label>
          <input className="form-control" name="displayName" id="displayName" autoComplete="name" maxLength={100} required /></div>}
        <div className="field"><label htmlFor="email">Email address</label>
          <input className="form-control" name="email" id="email" type="email" autoComplete="email"
            defaultValue={!register ? location.state?.email : ''} maxLength={256} required /></div>
        <PasswordField register={register} />
        {!register && <Link className="forgot-link" to="/forgot-password">Forgot password?</Link>}
        <button className="primary" type="submit">{busy ? 'Please wait…' : register ? 'Create account' : 'Sign in'}
          <ArrowRight size={17} aria-hidden="true" /></button>
      </fieldset>
    </form>
    <div className="switch">{register ? 'Already have an account?' : 'New participant?'}{' '}
      <Link to={register ? '/login' : '/register'}>{register ? 'Sign in' : 'Create an account'}</Link></div>
  </section>
}
