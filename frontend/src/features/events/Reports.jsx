import {Link,useParams,useOutletContext} from 'react-router-dom'
import {Ticket,Users,Armchair,TicketX} from 'lucide-react'
import {useResource,useFilters} from '../../hooks/data'
import {useOptions} from '../../hooks/options'
import {Heading,Panel,DataState,Filter,Pagination,ErrorBox} from '../../components/common/UI'
import {query} from '../../services/api'
import Metric from '../../components/common/Metric'
import BookingTable from '../bookings/BookingTable'
import ExportButtons from '../bookings/ExportButtons'
export default function Reports(){
 const {id}=useParams(),{base,area}=useOutletContext(),f=useFilters(),eventId=id||f.values.eventId
 const options=useOptions(!id?'/api/events/managed':null)
 const roster=useResource(area==='admin'||eventId?query(eventId?'/api/events/'+eventId+'/participants':'/api/bookings',f.values):null)
 const summary=useResource(eventId?'/api/reports/events/'+eventId:null)
 return <><Heading title={id?'Event report':'Reports'} description={id?'Registration and attendance for this event.':'Review registrations and export attendance records.'} action={<ExportButtons eventId={eventId}/>}/>
 {!id&&<div className="report-filter"><Filter label="Report scope" value={eventId} onChange={x=>f.filter('eventId',x)} options={[[ '',area==='admin'?'All events':'All owned events'],...(options.items||[]).map(e=>[e.id,e.title])]}/><ErrorBox error={options.error}/></div>}
 {eventId&&<DataState resource={summary}>{d=><><h2 className="section-title">{d.title}</h2><div className="metrics"><Metric label="Confirmed" value={d.confirmed} icon={Ticket}/><Metric label="Waitlisted" value={d.waitlisted} icon={Users} tone="ochre"/><Metric label="Available seats" value={d.availableSeats} icon={Armchair} tone="blue"/><Metric label="Cancelled" value={d.cancelled} icon={TicketX} tone="violet"/></div>
 <Panel title="Attendance"><div className="stat-strip">{['present','absent','unmarked'].map(k=><div key={k}><strong>{d.attendance[k]}</strong><span>{k}</span></div>)}</div></Panel></>}</DataState>}
 {(area==='admin'||eventId)?<Panel title="Registration records"><DataState resource={roster}>{d=><><BookingTable rows={d.items}/><Pagination data={d} onPage={f.page}/></>}</DataState></Panel>:<Panel title="Event reports"><div className="panel-body"><p>Select an event above to inspect its bookings and attendance. The CSV buttons export all your events while this scope is selected.</p></div></Panel>}</>
}
