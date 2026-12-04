import {useState} from 'react'
import {UserPlus} from 'lucide-react'
import {useAuth} from '../../context/AuthContext'
import {useResource,useAction,useFilters} from '../../hooks/data'
import {query} from '../../services/api'
import {roles,initials} from '../../utils/format'
import {Heading,Panel,DataState,SearchBox,Filter,Dialog,Confirm,Field,Pagination,ErrorBox,Badge} from '../../components/common/UI'
import Table from '../../components/tables/Table'
import PasswordField from '../../components/PasswordField'
export default function Users(){
 const {api,session}=useAuth(),f=useFilters(),r=useResource(query('/api/admin/users',f.values)),a=useAction()
 const [modal,set]=useState(null),[role,setRole]=useState('')
 function open(type,u){a.clear();set({type,u});setRole(u?.roles[0]||'Participant')}
 async function create(ev){ev.preventDefault();const body=Object.fromEntries(new FormData(ev.currentTarget));const ok=await a.run(()=>api('/api/admin/organisers',{method:'POST',body}),'Organiser account created.');if(ok)set(null)}
 async function change(){const u=modal.u,active=modal.type==='active';const ok=await a.run(()=>api('/api/admin/users/'+u.id+'/'+(active?'active':'role'),{method:'PUT',body:active?{isActive:!u.isActive}:{role}}),'User account updated.');if(ok)set(null)}
 return <><Heading title="People" description="Manage workspace access, account roles and organiser accounts." action={<button className="btn-solid" onClick={()=>open('create')}><UserPlus size={16}/>Create organiser</button>}/><Panel title="User directory"><div className="filters"><SearchBox label="Search people" value={f.values.search} onChange={x=>f.filter('search',x)}/><Filter label="Role" value={f.values.role} onChange={x=>f.filter('role',x)} options={[[ '', 'All roles'],...roles]}/><Filter label="Account status" value={f.values.isActive} onChange={x=>f.filter('isActive',x)} options={[[ '', 'All accounts'],['true','Active'],['false','Inactive']]}/></div>
 <DataState resource={r}>{d=><><Table rows={d.items} empty="No people found" columns={[
 ['Name',u=><div className="table-name"><span className="avatar">{initials(u.displayName)}</span><div><button className="text-button" onClick={()=>open('detail',u)}>{u.displayName}</button><small>{u.email}</small></div></div>],
 ['Role',u=>u.roles.join(', ')],['Status',u=><Badge value={u.isActive?'Active':'Inactive'}/>],['Account',u=><button className="btn-lightline mini" onClick={()=>open('detail',u)}>View details</button>]]}/><Pagination data={d} onPage={f.page}/></>}</DataState></Panel>
 {modal?.type==='create'&&<Dialog title="Create organiser" close={()=>!a.busy&&set(null)}><form onSubmit={create}><Field label="Full name"><input name="displayName" required maxLength={100}/></Field><Field label="Email address"><input name="email" type="email" required maxLength={256}/></Field><PasswordField register/><ErrorBox error={a.error}/><button className="btn-solid" disabled={a.busy}>Create account</button></form></Dialog>}
 {modal?.type==='detail'&&<Dialog title="User details" close={()=>set(null)}><h3>{modal.u.displayName}</h3><p>{modal.u.email}</p><dl className="facts"><dt>Role</dt><dd>{modal.u.roles.join(', ')}</dd><dt>Account status</dt><dd><Badge value={modal.u.isActive?'Active':'Inactive'}/></dd><dt>Account ID</dt><dd className="identifier">{modal.u.id}</dd></dl>
 {modal.u.id!==session.user.id&&<><Field label="Assign role"><select value={role} onChange={e=>setRole(e.target.value)}>{roles.map(r=><option key={r}>{r}</option>)}</select></Field><div className="actions"><button className="btn-solid" disabled={role===modal.u.roles[0]} onClick={()=>set({...modal,type:'role'})}>Change role</button><button className="btn-lightline" onClick={()=>set({...modal,type:'active'})}>{modal.u.isActive?'Deactivate':'Activate'} account</button></div></>}</Dialog>}
 {modal&&['role','active'].includes(modal.type)&&<Confirm title={modal.type==='role'?'Confirm role change':'Confirm account change'} busy={a.busy} error={a.error} onConfirm={change} onClose={()=>set({...modal,type:'detail'})} danger={modal.type==='active'&&modal.u.isActive}>{modal.type==='role'?'Assign '+role+' to '+modal.u.displayName+'?':(modal.u.isActive?'Deactivate ':'Activate ')+modal.u.displayName+'?'} Existing sessions will require a new sign-in.</Confirm>}</>
}
