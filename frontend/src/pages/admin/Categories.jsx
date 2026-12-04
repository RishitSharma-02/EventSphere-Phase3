import {useState} from 'react'
import {Plus,Tag} from 'lucide-react'
import {useAuth} from '../../context/AuthContext'
import {useResource,useAction,useFilters} from '../../hooks/data'
import {query} from '../../services/api'
import {Heading,Panel,DataState,SearchBox,Dialog,Confirm,Field,Pagination,ErrorBox} from '../../components/common/UI'
import Table from '../../components/tables/Table'
export default function Categories(){const {api}=useAuth(),f=useFilters(),r=useResource(query('/api/categories',f.values)),a=useAction(),[modal,set]=useState(null)
 function open(type,c){a.clear();set({type,c})}
 async function save(ev){ev.preventDefault();const name=new FormData(ev.currentTarget).get('name').trim();const ok=await a.run(()=>api('/api/categories'+(modal.c?'/'+modal.c.id:''),{method:modal.c?'PUT':'POST',body:{name}}),'Category saved.');if(ok)set(null)}
 async function remove(){const ok=await a.run(async()=>{await api('/api/categories/'+modal.c.id,{method:'DELETE'});return true},'Category deleted.');if(ok)set(null)}
 return <><Heading title="Categories" description="Organise events into categories for discovery and reporting." action={<button className="btn-solid" onClick={()=>open('edit')}><Plus size={16}/>Create category</button>}/>
 <Panel><div className="filters"><SearchBox label="Search categories" value={f.values.search} onChange={x=>f.filter('search',x)}/></div><DataState resource={r}>{d=><><Table rows={d.items} empty="No categories yet" columns={[[ 'Category',c=><div className="table-name"><span className="line-icon"><Tag size={16}/></span><strong>{c.name}</strong></div>],['Actions',c=><div className="actions"><button className="text-button" onClick={()=>open('edit',c)}>Edit</button><button className="text-button" onClick={()=>open('delete',c)}>Delete</button></div>]]}/><Pagination data={d} onPage={f.page}/></>}</DataState></Panel>
 {modal?.type==='edit'&&<Dialog title={modal.c?'Edit category':'Create category'} close={()=>!a.busy&&set(null)}><form onSubmit={save}><Field label="Category name"><input name="name" defaultValue={modal.c?.name} required maxLength={100}/></Field><ErrorBox error={a.error}/><button className="btn-solid" disabled={a.busy}>Save category</button></form></Dialog>}
 {modal?.type==='delete'&&<Confirm title="Delete category" label="Delete category" danger busy={a.busy} error={a.error} onClose={()=>set(null)} onConfirm={remove}>Delete {modal.c.name}? Categories assigned to an event must be kept.</Confirm>}</>
}
