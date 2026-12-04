import {Bell,CheckCheck,Check} from 'lucide-react'
import {Link,useOutletContext} from 'react-router-dom'
import {useAuth} from '../../context/AuthContext'
import {useAction,useFilters,useResource} from '../../hooks/data'
import {query} from '../../services/api'
import {stamp,kindName} from '../../utils/format'
import {Heading,Panel,Filter,DataState,ErrorBox,Pagination,Empty} from '../../components/common/UI'
export default function Notifications(){
 const {api}=useAuth(),{base}=useOutletContext(),a=useAction(),f=useFilters(),r=useResource(query('/api/notifications',f.values),30000)
 const unread=useResource('/api/notifications/unread-count',30000)
 function mark(id){a.run(()=>api('/api/notifications/'+(id?id+'/read':'read-all'),{method:'POST'}),'Inbox updated.')}
 return <><Heading title="Notifications" description="Booking confirmations, waitlist changes and event reminders." action={<button className="btn-lightline" disabled={a.busy||!unread.data?.count} onClick={()=>mark()}><CheckCheck size={16}/>Mark all as read</button>}/><ErrorBox error={a.error}/><Panel><div className="filters"><Filter label="Show" options={[[ '', 'All notifications'],['true','Unread only']]} value={f.values.unread} onChange={x=>f.filter('unread',x)}/></div><DataState resource={r}>{d=><>{d.items.length?<ul className="activity-list inbox">{d.items.map(n=><li key={n.id} className={n.readAt?'':'unread'}><span className="line-icon"><Bell size={17}/></span><div><strong>{kindName(n.kind)}</strong> <small>{n.readAt?'Read':'Unread'}</small><p>{n.message}</p><time>{stamp(n.createdAt)}</time>{n.eventId&&<Link to={base+'/events/'+n.eventId}>View event</Link>}</div>{!n.readAt&&<button className="btn-lightline" disabled={a.busy} onClick={()=>mark(n.id)}><Check size={14}/>Mark read</button>}</li>)}</ul>:<Empty title="No notifications"/>}<Pagination data={d} onPage={f.page}/></>}</DataState></Panel></>
}
