import {useAuth} from '../../context/AuthContext'
import {Field,Heading,ErrorBox,Panel} from '../../components/common/UI'
import {useAction} from '../../hooks/data'
import {Link} from 'react-router-dom'
import {initials} from '../../utils/format'
export default function Profile(){
  const {api,session:{user},updateUser}=useAuth(),a=useAction()
  function save(e){e.preventDefault();const displayName=new FormData(e.currentTarget).get('displayName').trim();a.run(async()=>updateUser(await api('/api/auth/profile',{method:'PUT',body:{displayName}})),'Profile updated.')}
  return <><Heading title="My profile" description="Manage your account details and sign-in options."/><div className="narrow"><Panel title="Account details"><div className="panel-body"><div className="profile-intro"><span className="avatar large">{initials(user.displayName)}</span><div><h3>{user.displayName}</h3><span>{user.email}</span></div></div>
    <dl className="facts"><dt>Account role</dt><dd>{user.roles.join(', ')}</dd><dt>Account ID</dt><dd className="identifier">{user.id}</dd></dl>
    <form onSubmit={save}><Field label="Display name"><input name="displayName" required maxLength={100} defaultValue={user.displayName}/></Field><ErrorBox error={a.error}/><button className="btn-solid" disabled={a.busy}>Save profile</button></form></div></Panel><Panel title="Password"><div className="panel-body"><p>Use a recovery code to set a new password.</p><Link to="/forgot-password">Request password reset</Link></div></Panel></div></>
}
