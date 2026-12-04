import {useRef,useState} from 'react'
import {Link,useNavigate,useOutletContext,useParams} from 'react-router-dom'
import {CalendarDays,MapPin,Video,Users,Clock3,ArrowUpRight,ClipboardList} from 'lucide-react'
import {useAuth} from '../../context/AuthContext'
import {useResource,useAction} from '../../hooks/data'
import {DataState,Heading,Panel,Badge,Confirm,MoreLink} from '../../components/common/UI'
import {stamp,eventActions} from '../../utils/format'
export default function EventDetail(){const {id}=useParams(),r=useResource('/api/events/'+id);return <DataState resource={r}>{e=><Detail e={e}/>}</DataState>}
function Detail({e}){
  const {base,area}=useOutletContext(),{api}=useAuth(),a=useAction(),navigate=useNavigate(),key=useRef(null),[intent,set]=useState(null)
  const rules=eventActions(e),manage=area!=='participant',path='/api/events/'+e.id,link=base+'/events/'+e.id
  const choices={publish:['Publish event','Participants will be able to register while registration is open.'],cancel:['Cancel event','All active registrations will be cancelled and participants notified.'],complete:['Complete event','This ends the event lifecycle. Its booking and attendance history will remain available.'],delete:['Delete draft','This draft will be permanently removed.'],book:[e.availableSeats>0?'Register for event':'Join waitlist','The server will confirm your booking status when you submit.'],withdraw:['Cancel booking','Your place will be released. Any eligible waitlist promotion happens immediately.']}
  function ask(name){a.clear();set(name);if(name==='book'&&!key.current)key.current=crypto.randomUUID()}
  async function confirm(){
    const [method,url]=intent==='book'?['POST',path+'/bookings']:intent==='withdraw'?['POST',path+'/bookings/'+e.myBookingId+'/cancel']:intent==='delete'?['DELETE',path]:['POST',path+'/'+intent]
    const ok=await a.run(async()=>{const data=await api(url,{method,headers:intent==='book'?{'Idempotency-Key':key.current}:undefined});return data||true},data=>intent==='book'?(data.status==='Waitlisted'?'You joined the waitlist.':'Your booking is confirmed.'):intent==='withdraw'?'Booking cancelled.':intent==='delete'?'Draft deleted.':'Event updated.')
    if(ok){key.current=null;set(null);if(intent==='delete')navigate(base+'/events')}
  }
  return <><Heading title={e.title} description={e.category+' · '+e.type+' event'} action={<Badge value={e.status}/>}/><div className="detail-layout"><Panel title="Event details"><div className="panel-body"><p className="description">{e.description}</p><dl className="detail-facts">
  {[[CalendarDays,'Starts',stamp(e.startsAt)],[Clock3,'Ends',stamp(e.endsAt)],[CalendarDays,'Registration closes',stamp(e.registrationClosesAt)],[e.type==='Online'?Video:MapPin,e.type==='Online'?'Meeting access':'Venue',e.type==='Online'?(e.meetingLink?<a href={e.meetingLink} target="_blank" rel="noreferrer">Open meeting <ArrowUpRight size={13}/></a>:'Available to confirmed participants'):e.venue]].map(([Icon,label,value])=><div key={label}><dt><Icon size={16}/>{label}</dt><dd>{value}</dd></div>)}</dl></div></Panel>
  <Panel title="Registration"><div className="panel-body"><div className="capacity-value">{e.availableSeats}<small>seats available</small></div><div className="track"><i style={{width:(e.confirmed/e.capacity*100)+'%'}}/></div><p className="muted small">{e.confirmed} confirmed · {e.capacity} capacity</p>
  {!manage&&<>{e.myBookingStatus&&<p>Your booking <Badge value={e.myBookingStatus}/></p>}{!e.myBookingStatus&&rules.register?<button className="btn-solid" onClick={()=>ask('book')}>{choices.book[0]}</button>:e.myBookingId&&rules.cancelBooking?<button className="btn-lightline" onClick={()=>ask('withdraw')}>Cancel booking</button>:!rules.register&&<p className="muted">Registration closed</p>}</>}
  {manage&&<MoreLink to={link+'/participants'}>Manage participants</MoreLink>}</div></Panel></div>
  {manage&&<Panel title="Manage event"><div className="panel-body actions">{rules.edit&&<Link className="btn-lightline" to={link+'/edit'}>Edit event</Link>}{['publish','complete','cancel','delete'].filter(k=>rules[k]).map(k=><button key={k} className={k==='publish'?'btn-solid':'btn-lightline'} onClick={()=>ask(k)}>{choices[k][0]}</button>)}<Link className="btn-lightline" to={link+'/report'}>Event report</Link></div></Panel>}
  {intent&&<Confirm title={choices[intent][0]} label={choices[intent][0]} danger={['delete','cancel','withdraw'].includes(intent)} error={a.error} busy={a.busy} onClose={()=>set(null)} onConfirm={confirm}>{choices[intent][1]}</Confirm>}</>
}
