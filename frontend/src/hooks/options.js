import {useEffect,useState} from 'react'
import {useAuth} from '../context/AuthContext'
import {useWorkspace} from '../context/Workspace'
import {query} from '../services/api'
// Lookups must include later pages on workspaces with more than 100 entries.
export function useOptions(path) {
  const {api}=useAuth(),{revision}=useWorkspace(),[result,setResult]=useState({})
  const [attempt,setAttempt]=useState(0)
  useEffect(()=>{if(!path)return;const c=new AbortController()
    async function load(){const items=[];let page=1;let total
      do{const sep=path.includes('?')?'&':'?';const r=await api(path+sep+'pageSize=100&page='+page++,{signal:c.signal});items.push(...r.items);total=r.total;if(!r.items.length)break}while(items.length<total)
      if(!c.signal.aborted)setResult({path,items})}
    load().catch(error=>{if(!c.signal.aborted)setResult({path,error})});return ()=>c.abort()
  },[path,api,revision,attempt])
  return {...(result.path===path?result:{}),reload:()=>setAttempt(n=>n+1)}
}
