import {number} from '../../utils/format'
export default function Metric({label,value,icon:Icon,detail,tone='teal'}){
  return <div className={'metric '+tone}><div className="metric-top"><span>{label}</span><span className="metric-icon"><Icon size={18}/></span></div><strong>{number(value)}</strong>{detail&&<small>{detail}</small>}</div>
}
