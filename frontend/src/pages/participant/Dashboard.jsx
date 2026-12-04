import {Ticket,Clock3,TicketX,Compass,Bell} from 'lucide-react'
import {Link,useOutletContext} from 'react-router-dom'
import {useResource} from '../../hooks/data'
import {Heading,Panel,DataState,Badge,MoreLink,Empty} from '../../components/common/UI'
import Metric from '../../components/common/Metric'
import {stamp,kindName} from '../../utils/format'
export default function ParticipantDashboard(){const {base}=useOutletContext(),r=useResource('/api/reports/participant')
return <><Heading title="My overview" description="Your upcoming events, booking updates and notifications." action={<Link className="btn-solid" to={base+'/events'}><Compass size={16}/>Discover events</Link>}/><DataState resource={r}>{d=><>
<div className="metrics three"><Metric label="Confirmed bookings" value={d.confirmedBookings} icon={Ticket}/><Metric label="Waitlisted" value={d.waitlistedBookings} icon={Clock3} tone="ochre"/><Metric label="Cancelled bookings" value={d.cancelledBookings} icon={TicketX} tone="blue"/></div>
<div className="overview-grid"><Panel title="Upcoming bookings" action={<MoreLink to={base+'/bookings'}>All bookings</MoreLink>}>{d.upcomingBookedEvents.length?<ul className="activity-list">{d.upcomingBookedEvents.map(b=><li key={b.bookingId}><div className="date-tile"><small>{new Date(b.startsAt).toLocaleDateString(undefined,{month:'short'})}</small><b>{new Date(b.startsAt).getDate()}</b></div><div><Link to={base+'/events/'+b.eventId}>{b.title}</Link><p>{stamp(b.startsAt)}</p></div><Badge value={b.status}/></li>)}</ul>:<Empty title="No upcoming bookings">Browse published events to reserve your first seat.</Empty>}</Panel>
<Panel title="Recent notifications" action={<MoreLink to={base+'/notifications'}>View all</MoreLink>}>{d.recentNotifications.length?<ul className="activity-list compact">{d.recentNotifications.map(n=><li key={n.id}><Bell size={16}/><div><strong>{kindName(n.kind)}</strong><p>{n.message}</p></div></li>)}</ul>:<Empty title="No notifications yet"/>}</Panel></div></>}</DataState></>}
