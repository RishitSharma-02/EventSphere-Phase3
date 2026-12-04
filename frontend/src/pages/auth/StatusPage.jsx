import {Link} from 'react-router-dom'
import {useAuth,accountArea} from '../../context/AuthContext'
import {ShieldX,FileQuestion} from 'lucide-react'
export function StatusPage({denied=false}){const {session}=useAuth();const Icon=denied?ShieldX:FileQuestion
  return <main className="status-page"><Icon size={36}/><h1>{denied?'Access restricted':'Page not found'}</h1><p>{denied?'Your role does not have access to this page.':'This address does not match an EventSphere page.'}</p><Link className="btn-solid" to={session?'/account/'+accountArea(session.user):'/login'}>{session?'Back to dashboard':'Back to sign in'}</Link></main>
}
