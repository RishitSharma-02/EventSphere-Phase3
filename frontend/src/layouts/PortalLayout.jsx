import {useEffect,useRef,useState} from 'react'
import {Link,NavLink,Outlet,useLocation,useNavigate,useParams} from 'react-router-dom'
import {LayoutDashboard,CalendarDays,Ticket,Users,Tags,ChartNoAxesColumnIncreasing,Settings2,Bell,UserRound,Menu,PanelLeftClose,ChevronDown,ChevronRight,LogOut,Building2,PanelLeftOpen,X} from 'lucide-react'
import {useAuth} from '../context/AuthContext'
import {areaName,initials} from '../utils/format'
import {Brand,ErrorBox,Dialog} from '../components/common/UI'
import {useResource} from '../hooks/data'
const nav=[
  ['Workspace',[['','Overview',LayoutDashboard],['events','Events',CalendarDays],['bookings','My bookings',Ticket,'participant'],['reports','Reports',ChartNoAxesColumnIncreasing,'admin organiser']]],
  ['Administration',[['users','People',Users,'admin'],['categories','Categories',Tags,'admin'],['settings','Settings',Settings2,'admin']]],
  ['Personal',[['notifications','Notifications',Bell],['profile','My profile',UserRound]]],
]
function Sidebar({area,base,onSelect,collapsed,unread}) {
  return <><Link to={base} className="brand-link" aria-label="EventSphere dashboard" onClick={onSelect}><Brand/></Link><nav aria-label="Workspace navigation">
    {nav.map(([section,items])=>{const show=items.filter(([, , ,roles])=>!roles||roles.split(' ').includes(area))
      return show.length>0 && <section key={section}><h2>{section}</h2>{show.map(([path,label,Icon])=>{
        const text=path==='events'&&area==='participant'?'Discover events':label
        return <NavLink key={path} end={!path} to={base+(path?'/'+path:'')} title={collapsed?text:undefined} onClick={onSelect}><Icon size={18}/><span>{text}</span>{path==='notifications'&&unread>0&&<small>{unread}</small>}</NavLink>})}</section>})}</nav>
    <div className="org-foot"><Building2 size={19}/><div><strong>XYZ Events</strong><small>Organisation workspace</small></div></div></>
}
export default function PortalLayout(){
  const {area}=useParams(),{session,signOut}=useAuth(),base='/account/'+area
  const unread=useResource('/api/notifications/unread-count',30000)
  const [collapsed,setCollapsed]=useState(false),[menu,setMenu]=useState(false),[profile,setProfile]=useState(false),[busy,setBusy]=useState(false),[error,setError]=useState(null)
  const userBox=useRef(null),menuButton=useRef(null)
  const location=useLocation(),navigate=useNavigate()
  useEffect(()=>{setMenu(false);setProfile(false);window.scrollTo(0,0)},[location.pathname])
  useEffect(()=>{if(!profile)return;function outside(e){if(!userBox.current?.contains(e.target))setProfile(false)}
    function esc(e){if(e.key==='Escape'){setProfile(false);menuButton.current?.focus()}}
    document.addEventListener('pointerdown',outside);document.addEventListener('keydown',esc)
    return ()=>{document.removeEventListener('pointerdown',outside);document.removeEventListener('keydown',esc)}
  },[profile])
  async function logout(){setBusy(true);try{await signOut();navigate('/login',{replace:true})}catch(e){setError(e)}finally{setBusy(false)}}
  const parts=location.pathname.slice(base.length).split('/').filter(Boolean)
  const labels={events:area==='participant'?'Discover events':'Events',users:'People',new:'Create event',edit:'Edit event',bookings:'My bookings',profile:'My profile',participants:'Participants'}
  const sidebar={area,base,collapsed,unread:unread.data?.count,onSelect:()=>setMenu(false)}
  return <div className={'portal '+(collapsed?'is-collapsed':'')}><a className="skip" href="#workspace-main">Skip to content</a><aside className="sidebar"><Sidebar {...sidebar}/></aside>
    {menu&&<Dialog title="Navigation" close={()=>setMenu(false)}><div className="mobile-sidebar"><Sidebar {...sidebar} collapsed={false}/></div></Dialog>}
    <div className="workspace"><header className="topbar"><button className="icon-btn desktop-nav" aria-label={collapsed?'Expand sidebar':'Collapse sidebar'} onClick={()=>setCollapsed(!collapsed)}>{collapsed?<PanelLeftOpen size={19}/>:<PanelLeftClose size={19}/>}</button>
    <button className="icon-btn mobile-nav" aria-label="Open navigation" onClick={()=>setMenu(true)}><Menu size={21}/></button>
    <nav className="crumbs" aria-label="Breadcrumb"><Link to={base}>Workspace</Link><ChevronRight size={14}/>{parts.length?parts.map((p,i)=><span key={i}>{i>0&&<ChevronRight size={14}/>} {i===0&&parts.length>1?<Link to={base+'/'+p}>{labels[p]||p}</Link>:labels[p]||(/^[0-9a-f-]{36}$/i.test(p)?'Event details':p)}</span>):<span>Overview</span>}</nav>
    <div className="top-actions"><Link className="icon-btn bell" to={base+'/notifications'} aria-label={'Notifications'+(unread.data?', '+unread.data.count+' unread':'')}><Bell size={20}/>{unread.data?.count>0&&<i/>}</Link>
    <div className="userbox" ref={userBox}><button ref={menuButton} className="user-toggle" aria-label="Account menu" aria-expanded={profile} onClick={()=>setProfile(!profile)}><span className="avatar">{initials(session.user.displayName)}</span><span className="user-title"><strong>{session.user.displayName}</strong><small>{session.user.roles[0]}</small></span><ChevronDown size={14}/></button>
    {profile&&<div className="account-menu"><small>{session.user.email}</small><Link to={base+'/profile'}><UserRound size={16}/>My profile</Link><button onClick={logout} disabled={busy}><LogOut size={16}/>Sign out of all sessions</button></div>}</div></div></header>
    <main id="workspace-main" className="workspace-main" tabIndex={-1}><ErrorBox error={error}/><Outlet context={{area,base}}/></main></div></div>
}
