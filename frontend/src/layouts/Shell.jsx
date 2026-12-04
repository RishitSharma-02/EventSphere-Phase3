import {Outlet} from 'react-router-dom'
import {Building2,LockKeyhole} from 'lucide-react'
import {Brand} from '../components/common/UI'
export default function Shell(){return <div className="auth-shell"><header><Brand/><span><Building2 size={15}/>XYZ Events Pvt Ltd</span></header><main className="auth-main"><Outlet/></main><footer><LockKeyhole size={14}/>EventSphere account services</footer></div>}
