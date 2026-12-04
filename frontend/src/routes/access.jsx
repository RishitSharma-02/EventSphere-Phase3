import {Navigate,Outlet,useOutletContext,useParams} from 'react-router-dom'
import {accountArea,useAuth} from '../context/AuthContext'
import {WorkspaceProvider} from '../context/Workspace'
import PortalLayout from '../layouts/PortalLayout'
import {useResource} from '../hooks/data'
import {DataState} from '../components/common/UI'
import {StatusPage} from '../pages/auth/StatusPage'
export function UserGate(){
  const {area}=useParams(),{session}=useAuth()
  if(!session)return <Navigate replace to="/login"/>
  if(area!==accountArea(session.user))return <StatusPage denied/>
  return <WorkspaceProvider key={session.user.id}><AccessCheck area={area}/></WorkspaceProvider>
}
function AccessCheck({area}){const access=useResource('/api/access/'+area);return <DataState resource={access}>{()=><PortalLayout/>}</DataState>}
export function RoleGate({allowed}){const {area}=useParams(),context=useOutletContext();return allowed.includes(area)?<Outlet context={context}/>:<StatusPage denied/>}
