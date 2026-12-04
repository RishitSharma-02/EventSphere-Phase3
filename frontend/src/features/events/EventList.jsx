import {CalendarDays,CalendarRange,MapPin,Video,Ticket,Plus,ArrowUpRight} from 'lucide-react'
import {Link,useOutletContext} from 'react-router-dom'
import {useResource,useFilters} from '../../hooks/data'
import {useOptions} from '../../hooks/options'
import {query} from '../../services/api'
import {Heading,Panel,DataState,SearchBox,Filter,Badge,Pagination,Empty,ErrorBox} from '../../components/common/UI'
import Table from '../../components/tables/Table'
import {date,time,dateBoundary,eventActions} from '../../utils/format'
export default function EventList(){
  const {area,base}=useOutletContext(),manage=area!=='participant',f=useFilters({sort:'start'}),v=f.values
  const cats=useOptions('/api/categories')
  const list=useResource(query('/api/events'+(manage?'/managed':''),{...v,from:dateBoundary(v.from),until:dateBoundary(v.until,true)}))
  return <><Heading title={manage?(area==='admin'?'All events':'My events'):'Discover events'} description={manage?'Manage event schedules, registrations and attendance.':'Find upcoming events and reserve your place.'} action={manage&&<Link className="btn-solid" to={base+'/events/new'}><Plus size={16}/>Create event</Link>}/><Panel>
  <div className="filters"><SearchBox label="Search events" value={v.search} onChange={x=>f.filter('search',x)}/><Filter label="Category" value={v.categoryId} onChange={x=>f.filter('categoryId',x)} options={[[ '', 'All categories'],...(cats.items||[]).map(c=>[c.id,c.name])]}/>
    <Filter label="Format" value={v.type} onChange={x=>f.filter('type',x)} options={[[ '', 'All formats'],'Online','Offline']}/>
    {manage&&<Filter label="Status" value={v.status} onChange={x=>f.filter('status',x)} options={[[ '', 'All statuses'],'Draft','Published','Completed','Cancelled']}/>}
    <Filter label="Sort" value={v.sort} onChange={x=>f.filter('sort',x)} options={[[ 'start','Earliest first'],['start-desc','Latest first'],['title','Title A–Z']]}/></div>
    <details className="date-filters"><summary>Date range</summary><div className="actions">{['from','until'].map(k=><label key={k}>{k==='from'?'From date':'Through date'}<input type="date" value={v[k]||''} onChange={e=>f.filter(k,e.target.value)}/></label>)}</div></details>
    <ErrorBox error={cats.error} retry={list.error?undefined:cats.reload}/><DataState resource={{...list,reload:()=>{list.reload();cats.reload()}}}>{d=><>{manage?<Table rows={d.items} empty="No matching events" columns={[
      ['Event',e=><div className="table-name"><span className="line-icon"><CalendarDays size={17}/></span><div><Link to={base+'/events/'+e.id}>{e.title}</Link><small>{e.category} · {e.type}</small></div></div>],
      ['Starts',e=><>{date(e.startsAt)}<small>{time(e.startsAt)}</small></>],['Bookings',e=>e.confirmed+' / '+e.capacity],['Status',e=><Badge value={e.status}/>],
      ['Details',e=><Link aria-label={'Open '+e.title} to={base+'/events/'+e.id}><ArrowUpRight size={18}/></Link>]]}/>:d.items.length?<div className="event-cards">{d.items.map(e=><EventCard key={e.id} event={e} base={base}/>)}</div>:<Empty title="No matching events">Try another filter or check back for new publications.</Empty>}<Pagination data={d} onPage={f.page}/></>}</DataState></Panel></>
}
function EventCard({event:e,base}){const Icon=e.type==='Online'?Video:MapPin
  const tone=['teal','blue','ochre','violet'][Array.from(e.category).reduce((s,c)=>s+c.charCodeAt(0),0)%4]
  return <article className={'event-card '+tone}><div className="event-band"><span className="category-label"><CalendarRange size={15}/>{e.category}</span><span className="date-tile"><small>{new Date(e.startsAt).toLocaleDateString(undefined,{month:'short'})}</small><b>{new Date(e.startsAt).getDate()}</b></span></div>
  <div className="event-card-body"><span className="small muted"><Icon size={14}/> {e.type}</span><h2><Link to={base+'/events/'+e.id}>{e.title}</Link></h2><p>{date(e.startsAt)} · {time(e.startsAt)}</p><div className="event-card-foot"><span><Ticket size={15}/> {e.availableSeats} seats available</span>{e.myBookingStatus?<Badge value={e.myBookingStatus}/>:!eventActions(e).register?<Badge value="Closed"/>:null}</div></div></article>
}
