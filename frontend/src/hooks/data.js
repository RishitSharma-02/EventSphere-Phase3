import {useEffect,useRef,useState} from 'react'
import {useAuth} from '../context/AuthContext'
import {useWorkspace} from '../context/Workspace'
export function useResource(path, interval = 0) {
  const {api}=useAuth()
  const {revision}=useWorkspace()
  const [attempt,retry]=useState(0)
  const [result,setResult]=useState({})
  useEffect(()=>{
    if(!path) return
    const controller=new AbortController()
    async function load() {
      try {
        const data=await api(path,{signal:controller.signal})
        if(!controller.signal.aborted) setResult({path,data})
      } catch(error) {if(!controller.signal.aborted) setResult({path,error})}
    }
    load()
    const timer=interval && setInterval(load,interval)
    return ()=>{controller.abort();if(timer) clearInterval(timer)}
  },[path,api,revision,attempt,interval])
  return {...(result.path===path?result:{}),reload:()=>retry(n=>n+1)}
}
export function useAction() {
  const {notify,refresh}=useWorkspace()
  const [error,setError]=useState(null)
  const [busy,setBusy]=useState(false)
  const lock=useRef(false)
  async function run(fn, message) {
    if(lock.current) return
    lock.current=true;setBusy(true);setError(null)
    try {const result=await fn();refresh();if(message) notify(typeof message==='function'?message(result):message);return result}
    catch(e){setError(e)}
    finally{lock.current=false;setBusy(false)}
  }
  return {run,busy,error,clear:()=>setError(null)}
}
export function useFilters(defaults={}) {
  const [values,setValues]=useState({page:1,pageSize:10,...defaults})
  const filter=(key,value)=>setValues(old=>({...old,[key]:value,page:1}))
  return {values,filter,page:n=>setValues(old=>({...old,page:n}))}
}
