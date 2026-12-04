import {useState,useRef} from 'react'
import {Link} from 'react-router-dom'
import {request} from '../../services/api'
import {Field,ErrorBox} from '../../components/common/UI'
import PasswordField from '../../components/PasswordField'
export default function Recovery({reset}){
  const [done,setDone]=useState(false),[busy,setBusy]=useState(false),[error,setError]=useState(null);const lock=useRef(false)
  async function submit(e){e.preventDefault();if(lock.current)return;lock.current=true;setBusy(true);setError(null)
    const v=new FormData(e.currentTarget),email=v.get('email').trim()
    try{await request('/api/auth/'+(reset?'reset-password':'forgot-password'),{method:'POST',body:reset?{email,token:v.get('token').trim(),newPassword:v.get('password')}:{email}});setDone(true)}
    catch(err){setError(err)}finally{lock.current=false;setBusy(false)}}
  return <section className="auth-card"><h1>{reset?'Reset password':'Forgot password?'}</h1><p>{reset?'Enter your recovery code and choose a new password.':'Request a recovery code for your account email.'}</p><ErrorBox error={error}/>
    {done?<div className="notice" role="status">{reset?'Password updated. Sign in with your new password.':'If your account is eligible, a recovery code will be delivered.'}</div>:<form onSubmit={submit}><fieldset disabled={busy}>
      <Field label="Email address"><input name="email" type="email" maxLength={256} required autoComplete="email"/></Field>
      {reset&&<><Field label="Recovery code"><textarea name="token" required maxLength={4096} autoComplete="off"/></Field><PasswordField register/></>}
      <button className="primary" type="submit">{busy?'Please wait…':reset?'Save new password':'Request recovery code'}</button></fieldset></form>}
    <div className="switch">{!reset&&<Link to="/reset-password">Use a recovery code</Link>}<Link to="/login">Back to sign in</Link></div></section>
}
