import {createContext, useContext, useState, useEffect, useCallback} from 'react'
const Workspace = createContext(null)
export function WorkspaceProvider({children}) {
  const [revision,setRevision]=useState(0)
  const [message,setMessage]=useState('')
  const refresh=useCallback(()=>setRevision(v=>v+1),[])
  const notify=useCallback(text=>setMessage({text}),[])
  useEffect(()=>{if(message){const t=setTimeout(()=>setMessage(''),5500);return ()=>clearTimeout(t)}},[message])
  return <Workspace.Provider value={{revision,refresh,notify}}>{children}
    {message && <div className="app-toast" role="status">{message.text}<button aria-label="Dismiss notification" onClick={()=>setMessage('')}>×</button></div>}
  </Workspace.Provider>
}
export const useWorkspace=()=>useContext(Workspace)
