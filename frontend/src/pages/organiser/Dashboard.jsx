import {CalendarDays,Users,Ticket,Armchair,Plus} from 'lucide-react'
import {Link,useOutletContext} from 'react-router-dom'
import {useResource} from '../../hooks/data'
import {Heading,Panel,DataState,Badge,MoreLink} from '../../components/common/UI'
import Metric from '../../components/common/Metric'
import Table from '../../components/tables/Table'
import {stamp} from '../../utils/format'
export default function OrganiserDashboard(){const {base}=useOutletContext(),r=useResource('/api/reports/organiser')
return <><Heading title="Organiser overview" description="Plan your events and follow registrations and attendance." action={<Link className="btn-solid" to={base+'/events/new'}><Plus size={16}/>Create event</Link>}/><DataState resource={r}>{d=><>
<div className="metrics"><Metric label="My events" value={d.totalOwnedEvents} icon={CalendarDays} detail={d.upcomingEvents+' upcoming'}/><Metric label="Confirmed bookings" value={d.confirmedBookings} icon={Ticket} detail="Across your events" tone="blue"/><Metric label="Available seats" value={d.availableSeats} icon={Armchair} detail="Across upcoming events" tone="ochre"/><Metric label="Waitlisted" value={d.waitlistedParticipants} icon={Users} detail="Awaiting an available seat" tone="violet"/></div>
<div className="overview-grid equal"><Panel title="Upcoming capacity"><div className="panel-body"><div className="capacity-value">{d.capacityUtilizationPercent}<small>% occupied</small></div><div className="track"><i style={{width:d.capacityUtilizationPercent+'%'}}/></div><p className="muted small">{d.upcomingCapacity-d.availableSeats} of {d.upcomingCapacity} seats confirmed</p></div></Panel>
<Panel title="Attendance summary"><div className="stat-strip">{['present','absent','unmarked'].map(k=><div key={k}><strong>{d.attendance[k]}</strong><span>{k}</span></div>)}</div></Panel></div>
<Panel title="Recent registrations" action={<MoreLink to={base+'/reports'}>Reports</MoreLink>}><Table rows={d.recentRegistrations} empty="No registrations yet" columns={[[ 'Participant',b=>b.participant],['Event',b=><Link to={base+'/events/'+b.eventId}>{b.eventTitle}</Link>],['Status',b=><Badge value={b.status}/>],['Registered',b=>stamp(b.createdAt)]]}/></Panel></>}</DataState></>}
