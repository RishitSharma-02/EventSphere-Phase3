import {useState} from 'react'
import {Link,useNavigate,useOutletContext,useParams} from 'react-router-dom'
import {useAuth} from '../../context/AuthContext'
import {useResource,useAction} from '../../hooks/data'
import {useOptions} from '../../hooks/options'
import {Field,Heading,Panel,ErrorBox,DataState} from '../../components/common/UI'
import {localInput,eventActions} from '../../utils/format'
export default function EventForm(){const {id}=useParams(),r=useResource(id?'/api/events/'+id:null)
  return id?<DataState resource={r}>{e=>eventActions(e).edit?<Editor key={e.id} event={e}/>:<p role="alert">This event can no longer be edited.</p>}</DataState>:<Editor/>}
function Editor({event:e}){
  const {area,base}=useOutletContext(),{api}=useAuth(),a=useAction(),navigate=useNavigate(),categories=useOptions('/api/categories')
  const owners=useOptions(area==='admin'&&!e?'/api/admin/users?role=Event%20Organiser&isActive=true':null)
  const [type,setType]=useState(e?.type||'Offline'),[validation,setValidation]=useState('')
  async function save(ev){ev.preventDefault();setValidation('');const v=Object.fromEntries(new FormData(ev.currentTarget))
    const input={...v,type,capacity:Number(v.capacity),startsAt:new Date(v.startsAt).toISOString(),endsAt:new Date(v.endsAt).toISOString(),registrationClosesAt:new Date(v.registrationClosesAt).toISOString()}
    if(input.endsAt<=input.startsAt || input.registrationClosesAt>input.startsAt){setValidation('The end must follow the start, and registration must close by the start.');return}
    const result=await a.run(()=>api('/api/events'+(e?'/'+e.id:''),{method:e?'PUT':'POST',body:input}),e?'Event updated.':'Draft event created.')
    if(result)navigate(base+'/events/'+result.id)
  }
  return <><Heading title={e?'Edit event':'Create event'} description={e?'Update the event details and schedule.':'Create a draft, then publish it when registration can open.'}/><form className="form-layout" onSubmit={save}><fieldset disabled={a.busy}><Panel title="Event details"><div className="panel-body"><Field label="Event title"><input name="title" required maxLength={180} defaultValue={e?.title}/></Field><Field label="Description"><textarea rows={3} name="description" required maxLength={4000} defaultValue={e?.description}/></Field>
  <div className="form-grid"><Field label="Category"><select key={`${e?.categoryId || ''}-${categories.items ? 'loaded' : 'loading'}`} name="categoryId" defaultValue={e?.categoryId||''} required><option value="">Select category</option>{(categories.items||[]).map(c=><option key={c.id} value={c.id}>{c.name}</option>)}{e&&!categories.items&&<option value={e.categoryId}>{e.category}</option>}</select></Field>
  <Field label="Event format"><select value={type} onChange={ev=>setType(ev.target.value)}><option>Offline</option><option>Online</option></select></Field></div>
  {type==='Online'?<Field label="HTTPS meeting link"><input key="link" name="meetingLink" type="url" pattern="https://.+" required maxLength={2048} defaultValue={e?.meetingLink||''}/></Field>:<Field label="Venue"><input key="venue" name="venue" required maxLength={300} defaultValue={e?.venue||''}/></Field>}
  {area==='admin'&&!e&&<Field label="Event organiser"><select name="organiserId" required defaultValue=""><option value="">Select organiser</option>{(owners.items||[]).map(u=><option key={u.id} value={u.id}>{u.displayName} · {u.email}</option>)}</select></Field>}
  <ErrorBox error={categories.error||owners.error}/></div></Panel>
  <Panel title="Schedule and capacity"><div className="panel-body"><p className="muted small">Local time · {Intl.DateTimeFormat().resolvedOptions().timeZone}</p><div className="form-grid">
  {[['startsAt','Starts at'],['endsAt','Ends at'],['registrationClosesAt','Registration closes']].map(([key,label])=><Field key={key} label={label}><input name={key} type="datetime-local" required defaultValue={localInput(e?.[key])}/></Field>)}
  <Field label="Maximum capacity"><input name="capacity" type="number" min={Math.max(1,e?.confirmed||0)} max={2147483647} required defaultValue={e?.capacity||''}/></Field></div></div></Panel>
  <ErrorBox error={validation||a.error}/><div className="actions end"><Link className="btn-lightline" to={base+'/events'+(e?'/'+e.id:'')}>Cancel</Link><button className="btn-solid" disabled={a.busy}>{a.busy?'Saving…':e?'Save changes':'Create draft'}</button></div></fieldset></form></>
}
