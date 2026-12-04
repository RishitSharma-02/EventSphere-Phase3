import {AreaChart,Area,CartesianGrid,Tooltip,XAxis,YAxis,ResponsiveContainer} from 'recharts'
import {Empty} from '../common/UI'
export function dailySeries(rows,now=new Date()){
  const day=new Date(Date.UTC(now.getUTCFullYear(),now.getUTCMonth(),now.getUTCDate()))
  const values=new Map(rows.map(r=>[r.day.slice(0,10),r.registrations]))
  return Array.from({length:30},(_,i)=>{const d=new Date(day.valueOf()-(29-i)*86400000);return {day:d.toISOString().slice(0,10),registrations:values.get(d.toISOString().slice(0,10))||0}})
}
const short=d=>new Date(d+'T12:00:00Z').toLocaleDateString(undefined,{day:'numeric',month:'short',timeZone:'UTC'})
export function Trend({rows}){
  const data=dailySeries(rows)
  if(!rows.length)return <Empty title="No registrations in the last 30 days"/>
  return <div className="chart-box" aria-label="Daily registrations over the last 30 UTC days"><ResponsiveContainer width="100%" height={186} minWidth={0}>
    <AreaChart data={data} margin={{left:-24,top:14,right:18,bottom:0}}><defs><linearGradient id="trend-fill" x1="0" y1="0" x2="0" y2="1"><stop offset="0%" stopColor="#359b93" stopOpacity={.24}/><stop offset="100%" stopColor="#359b93" stopOpacity={.03}/></linearGradient></defs>
    <CartesianGrid vertical={false} stroke="#e1e7eb" strokeDasharray="3 4"/><XAxis tick={{fontSize:11}} tickLine={false} axisLine={false} dataKey="day" ticks={[0,7,14,21,29].map(i=>data[i].day)} tickFormatter={short}/><YAxis allowDecimals={false} axisLine={false} tickLine={false} tick={{fontSize:11}}/>
    <Tooltip labelFormatter={short}/><Area name="Registrations" type="linear" dataKey="registrations" stroke="#16807c" strokeWidth={2.6} fill="url(#trend-fill)" isAnimationActive={false}/></AreaChart></ResponsiveContainer>
    <details className="chart-data"><summary>View chart data</summary><ul>{rows.map(r=><li key={r.day}>{short(r.day.slice(0,10))} · {r.registrations}</li>)}</ul></details></div>
}
const tones=['#287975','#668bad','#aa8a5b','#8981a2','#879b8d']
export function Distribution({rows}){
  const total=rows.reduce((s,r)=>s+r.events,0)
  if(!total)return <Empty title="No events by category yet"/>
  return <div className="distribution">{[...rows].sort((a,b)=>b.events-a.events).map((r,i)=><div key={r.category}><div><span>{r.category}</span><strong>{r.events}</strong></div><div className="track"><i style={{width:(r.events/total*100)+'%',background:tones[i%tones.length]}}/></div></div>)}</div>
}
