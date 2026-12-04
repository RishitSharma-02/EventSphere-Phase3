import {Link,useOutletContext} from 'react-router-dom'
import Table from '../../components/tables/Table'
import {Badge} from '../../components/common/UI'
import {stamp} from '../../utils/format'
export default function BookingTable({rows,mode='manager',action}){
  const {base}=useOutletContext()
  const cols=[]
  if(mode!=='mine')cols.push(['Participant',b=><div><strong>{b.participant}</strong><small>{b.email}</small></div>])
  if(mode!=='event')cols.push(['Event',b=><Link to={base+'/events/'+b.eventId}>{b.eventTitle}</Link>])
  cols.push(['Booking',b=><Badge value={b.status}/>],['Attendance',b=>b.status==='Confirmed'?<Badge value={b.attendance}/>:<span aria-label="Not applicable">—</span>],['Registered',b=>stamp(b.createdAt)])
  if(action)cols.push(['Actions',action])
  return <Table rows={rows} columns={cols} empty="No matching bookings"/>
}
