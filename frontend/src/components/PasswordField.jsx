import { useState } from 'react'
import { Eye, EyeOff } from 'lucide-react'

export default function PasswordField({ register }) {
  const [visible, setVisible] = useState(false)
  const Icon = visible ? EyeOff : Eye
  return <div className="field">
    <label htmlFor="password">Password</label>
    <div className="password-wrap">
      <input id="password" name="password" className="form-control" type={visible ? 'text' : 'password'}
        autoComplete={register ? 'new-password' : 'current-password'} required maxLength={128}
        minLength={register ? 12 : 1} aria-describedby={register ? 'password-rule' : undefined} />
      <button type="button" className="reveal" aria-label={visible ? 'Hide password' : 'Show password'}
        onClick={() => setVisible(!visible)}><Icon size={18} aria-hidden="true" /></button>
    </div>
    {register && <small id="password-rule">Use at least 12 characters, including uppercase, lowercase, a number and a symbol.</small>}
  </div>
}
