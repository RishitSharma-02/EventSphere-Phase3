import {Download} from 'lucide-react'
import {useState} from 'react'
import {useAuth} from '../../context/AuthContext'
import {download,query} from '../../services/api'
import {ErrorBox} from '../../components/common/UI'
export default function ExportButtons({eventId}){
  const {api}=useAuth(),[busy,setBusy]=useState(''),[error,setError]=useState(null)
  async function save(name){setBusy(name);setError(null);try{const blob=await api(query('/api/reports/'+name+'.csv',{eventId}),{file:true});download(blob,name+'.csv')}catch(e){setError(e)}finally{setBusy('')}}
  return <div><div className="actions">{['registrations','attendance'].map(n=><button key={n} disabled={!!busy} onClick={()=>save(n)} className="btn-lightline"><Download size={15}/>{n==='registrations'?'Registrations CSV':'Attendance CSV'}</button>)}</div><ErrorBox error={error}/></div>
}
