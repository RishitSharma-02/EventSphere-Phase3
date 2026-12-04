import {Link,useOutletContext} from 'react-router-dom'
import {useFilters,useResource} from '../../hooks/data'
import {query} from '../../services/api'
import {Heading,Panel,SearchBox,Filter,Pagination,DataState} from '../../components/common/UI'
import BookingTable from './BookingTable'
export const statuses=[['','All statuses'],'Confirmed','Waitlisted','Cancelled']
export default function Bookings(){const {base}=useOutletContext(),f=useFilters(),r=useResource(query('/api/bookings/mine',f.values))
return <><Heading title="My bookings" description="Review your registrations, waitlist entries and booking history."/><Panel><div className="filters"><SearchBox label="Search bookings" value={f.values.search} onChange={x=>f.filter('search',x)}/><Filter label="Booking status" options={statuses} value={f.values.status} onChange={x=>f.filter('status',x)}/></div>
<DataState resource={r}>{d=><><BookingTable rows={d.items} mode="mine" action={b=><Link to={base+'/events/'+b.eventId}>View event</Link>}/><Pagination data={d} onPage={f.page}/></>}</DataState></Panel></>}
