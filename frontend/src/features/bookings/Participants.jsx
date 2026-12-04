import {useState} from 'react'
import {Link,useOutletContext,useParams} from 'react-router-dom'
import {UserPlus} from 'lucide-react'
import {useAuth} from '../../context/AuthContext'
import {useResource,useFilters,useAction} from '../../hooks/data'
import {query} from '../../services/api'
import {DataState,Heading,Panel,Filter,SearchBox,Pagination,Badge,Dialog,Confirm,Field,ErrorBox} from '../../components/common/UI'
import {eventActions} from '../../utils/format'
import BookingTable from './BookingTable'
import {statuses} from './Bookings'
import ExportButtons from './ExportButtons'
export default function Participants(){const {id}=useParams(),r=useResource('/api/events/'+id);return <DataState resource={r}>{e=><Roster e={e}/>}</DataState>}
function Roster({e}){
 const {api}=useAuth(),a=useAction(),f=useFilters(),path='/api/events/'+e.id,r=useResource(query(path+'/participants',f.values))
 const [dialog,set]=useState(null),rules=eventActions(e)
 function open(type,b){a.clear();set({type,b})}
 async function save(ev){ev.preventDefault();const v=Object.fromEntries(new FormData(ev.currentTarget)),b=dialog.b
  const target=dialog.type==='add'?path+'/participants/'+v.participantId+'/booking':path+'/bookings/'+b.id+'/attendance'
  const ok=await a.run(()=>api(target,dialog.type==='add'?{method:'POST'}:{method:'PUT',body:{attendance:v.attendance}}),x=>dialog.type==='add'?'Booking status: '+x.status+'.':'Attendance updated.')
  if(ok)set(null)}
 async function cancel(){const ok=await a.run(()=>api(path+'/bookings/'+dialog.b.id+'/cancel',{method:'POST'}),'Booking cancelled.');if(ok)set(null)}
 return <><Heading title="Participants" description={e.title+' · '+e.confirmed+' confirmed · '+e.availableSeats+' available seats'} action={rules.register&&<button className="btn-solid" onClick={()=>open('add')}><UserPlus size={16}/>Add participant</button>}/>
 <Panel><div className="filters"><SearchBox label="Search participants" value={f.values.search} onChange={x=>f.filter('search',x)}/><Filter label="Booking status" options={statuses} value={f.values.status} onChange={x=>f.filter('status',x)}/><Filter label="Attendance" options={[[ '', 'All attendance'],'Unmarked','Present','Absent']} value={f.values.attendance} onChange={x=>f.filter('attendance',x)}/></div>
 <DataState resource={r}>{d=><><BookingTable rows={d.items} mode="event" action={b=><div className="actions">{rules.attendance&&b.status==='Confirmed'&&<button className="text-button" onClick={()=>open('mark',b)}>Mark attendance</button>}{rules.cancelBooking&&b.status!=='Cancelled'&&<button className="text-button" onClick={()=>open('cancel',b)}>Cancel booking</button>}</div>}/><Pagination data={d} onPage={f.page}/></>}</DataState></Panel>
 <ExportButtons eventId={e.id}/>
 {dialog?.type==='cancel'?<Confirm title="Cancel participant booking" label="Cancel booking" danger onClose={()=>set(null)} onConfirm={cancel} error={a.error} busy={a.busy}>Cancel the booking for {dialog.b.participant}?</Confirm>:dialog&&<Dialog title={dialog.type==='add'?'Add participant':'Mark attendance'} close={()=>!a.busy&&set(null)}><form onSubmit={save}>
 {dialog.type==='add'?<Field label="Participant account ID" hint="Available on the participant’s My profile page."><input name="participantId" pattern="[0-9a-fA-F]{8}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{12}" required/></Field>:<Field label={'Attendance for '+dialog.b.participant}><select name="attendance" defaultValue={dialog.b.attendance}>{['Unmarked','Present','Absent'].map(x=><option key={x}>{x}</option>)}</select></Field>}
 <ErrorBox error={a.error}/><button className="btn-solid" disabled={a.busy}>{dialog.type==='add'?'Register participant':'Save attendance'}</button></form></Dialog>}</>
}
