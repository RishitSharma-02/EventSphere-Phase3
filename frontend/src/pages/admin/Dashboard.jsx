import {Users,CalendarDays,Ticket,CalendarClock,Plus,Activity} from 'lucide-react'
import {Link,useOutletContext} from 'react-router-dom'
import {useResource} from '../../hooks/data'
import {Heading,Panel,DataState,Empty,MoreLink} from '../../components/common/UI'
import {Trend,Distribution} from '../../components/charts/ReportCharts'
import Metric from '../../components/common/Metric'
import {kindName,stamp} from '../../utils/format'
export default function AdminDashboard(){const {base}=useOutletContext(),r=useResource('/api/reports/admin')
return <><Heading title="Workspace overview" description="Events, registrations and activity across your organisation." action={<Link className="btn-solid" to={base+'/events/new'}><Plus size={16}/>Create event</Link>}/><DataState resource={r}>{d=><>
<div className="metrics"><Metric label="Total users" value={d.totalUsers} icon={Users} detail={d.totalParticipants+' participants · '+d.totalOrganisers+(d.totalOrganisers===1?' organiser':' organisers')}/>
<Metric label="Total events" value={d.totalEvents} icon={CalendarDays} detail={d.publishedEvents+' published'} tone="blue"/>
<Metric label="Registrations" value={d.totalRegistrations} icon={Ticket} detail={d.confirmed+' confirmed · '+d.waitlisted+' waitlisted'} tone="violet"/>
<Metric label="Upcoming events" value={d.upcomingEvents} icon={CalendarClock} detail="Published with a future start" tone="ochre"/></div>
<div className="overview-grid"><Panel title="Registration activity" action={<span className="meta-pill">Last 30 days</span>}><Trend rows={d.bookingTrends}/></Panel>
<Panel title="Events by category"><Distribution rows={d.categoryDistribution}/></Panel></div>
<Panel title="Recent activity" action={<MoreLink to={base+'/reports'}>Reports</MoreLink>}>{d.recentActivity.length?<ul className="activity-list">{d.recentActivity.map((a,i)=><li key={i}><span className="line-icon"><Activity size={16}/></span><div><strong>{kindName(a.kind)}</strong><p>{a.message}</p></div><time>{stamp(a.createdAt)}</time></li>)}</ul>:<Empty title="No booking activity yet"/>}</Panel></>}</DataState></>}
